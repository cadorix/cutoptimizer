using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

[assembly: AssemblyTitle("CutOptimizer MCP server")]
[assembly: AssemblyProduct("CutOptimizer")]
[assembly: AssemblyCompany("Cadorix")]
[assembly: AssemblyCopyright("Copyright © Cadorix 2026")]
[assembly: ComVisible(false)]
[assembly: AssemblyVersion("2.8.0.0")]
[assembly: AssemblyFileVersion("2.8.0.0")]
[assembly: AssemblyInformationalVersion("2.8")]

namespace CutOptimizerAddin
{
    // v2.8 CutOptimizerMcp.exe - MCP server (Model Context Protocol, stdio, JSON-RPC 2.0, one message per line) that an
    // AI client (Claude Desktop, Claude Code, Cursor …) starts. Every tool call is forwarded to the named pipe of the
    // CutOptimizer add-in inside SOLIDWORKS (AgentServer.cs) - this process has no logic of its own, no network and
    // no licence check (the add-in checks). Tool descriptions: mcp/tools.json (embedded). User documentation: docs/mcp.md.
    //   CutOptimizerMcp.exe                 MCP server on stdin / stdout (what the AI client runs)
    //   CutOptimizerMcp.exe --setup-claude  allow agents + add "cutoptimizer" to the Claude Desktop config (installer task)
    //   CutOptimizerMcp.exe --setup-cursor  the same for Cursor (%USERPROFILE%\.cursor\mcp.json)
    //   CutOptimizerMcp.exe --remove        remove "cutoptimizer" from the Claude Desktop / Cursor configs
    //   CutOptimizerMcp.exe --enable | --disable | --status
    //   CutOptimizerMcp.exe --call <tool> [json arguments]   one call, prints the answer (tests, scripts)
    //   CutOptimizerMcp.exe --upload-preview   v2.10, started by the add-in only: sends an encrypted 3D preview (QR codes)
    //                                          when a firewall rule blocks SOLIDWORKS itself from the internet
    //                                          (Model3dLink.Upload); the only network use of this program.
    public static class McpProgram
    {
        public const string ServerName = "cutoptimizer";
        public const string PipePrefix = "CutOptimizer.Agent.";
        public const string AgentsKey = @"Software\CutOptimizer\Agents";
        private static readonly string[] Protocols = { "2025-06-18", "2025-03-26", "2024-11-05" };

        private static TextWriter output;
        private static readonly object outputLock = new object();
        private static long nextPipeId;

        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                if (args.Length == 0) return Serve();
                string command = args[0].ToLowerInvariant();
                switch (command)
                {
                    case "--setup-claude": return Setup(true, false);
                    case "--setup-cursor": return Setup(false, true);
                    case "--remove": return Remove();
                    case "--enable": SetAgents(true); Console.WriteLine("AI agents allowed."); return 0;
                    case "--disable": SetAgents(false); Console.WriteLine("AI agents switched off."); return 0;
                    case "--status": return PrintStatus();
                    case "--call":
                        if (args.Length < 2) { Console.Error.WriteLine("Usage: CutOptimizerMcp.exe --call <tool> [json arguments]"); return 1; }
                        return CallOnce(args[1], args.Length > 2 ? args[2] : "{}");
                    case "--upload-preview": return UploadPreview();
                    case "--help": case "-h": case "/?":
                        Console.WriteLine("CutOptimizer MCP server " + Version() + ". Without arguments it speaks MCP on stdin/stdout.");
                        Console.WriteLine("Options: --setup-claude, --setup-cursor, --remove, --enable, --disable, --status, --call <tool> [json]. See docs/mcp.md.");
                        return 0;
                    default:
                        Console.Error.WriteLine("Unknown option " + args[0] + " (--help).");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("CutOptimizerMcp: " + ex.Message);
                return 2;
            }
        }

        // ---------------------------------------------------------------- 3D preview upload for the add-in (v2.10)

        /// <summary>
        /// stdin: one JSON line {"url", "token", "file", "agent"} (the token never on the command line);
        /// stdout: one JSON line {"status": HTTP status, "body": answer} or {"status": 0, "error": message}.
        /// Only https (or http to localhost for tests) and the PUT of that file; no redirects, so the token stays with the host.
        /// </summary>
        private static int UploadPreview()
        {
            Dictionary<string, object> answer = new Dictionary<string, object>();
            try
            {
                string line;
                using (StreamReader input = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false))) line = input.ReadLine();
                Dictionary<string, object> job = MiniJson.AsObject(MiniJson.Parse(line ?? ""));
                if (job == null) throw new InvalidOperationException("no request");
                string url = MiniJson.GetString(job, "url") ?? "", token = MiniJson.GetString(job, "token") ?? "", file = MiniJson.GetString(job, "file") ?? "";
                Uri uri;
                if (!Uri.TryCreate(url, UriKind.Absolute, out uri)
                    || !(uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && (uri.Host == "localhost" || uri.Host == "127.0.0.1"))))
                    throw new InvalidOperationException("not an https address");
                byte[] blob = File.ReadAllBytes(file);
                try { System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072; } catch { }
                System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(uri);
                request.Method = "PUT";
                request.ContentType = "application/octet-stream";
                request.Accept = "application/json";
                request.UserAgent = MiniJson.GetString(job, "agent") ?? "CutOptimizer";
                request.Timeout = 60000;
                request.ReadWriteTimeout = 60000;
                request.AllowAutoRedirect = false;
                request.Headers[System.Net.HttpRequestHeader.Authorization] = "Bearer " + token;
                try
                {
                    System.Net.IWebProxy proxy = System.Net.WebRequest.DefaultWebProxy;
                    if (proxy != null) proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                    request.Proxy = proxy;
                }
                catch { }
                request.ContentLength = blob.Length;
                System.Net.HttpWebResponse response;
                try
                {
                    using (Stream stream = request.GetRequestStream()) stream.Write(blob, 0, blob.Length);
                    response = (System.Net.HttpWebResponse)request.GetResponse();
                }
                catch (System.Net.WebException ex)
                {
                    response = ex.Response as System.Net.HttpWebResponse;
                    if (response == null) throw;
                }
                using (response)
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    answer["status"] = (long)(int)response.StatusCode;
                    answer["body"] = reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                answer["status"] = 0L;
                answer["error"] = ex.Message;
            }
            using (StreamWriter result = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false))) result.WriteLine(MiniJson.Write(answer));
            return 0;
        }

        public static string Version()
        {
            object[] attributes = typeof(McpProgram).Assembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
            return attributes.Length > 0 ? ((AssemblyInformationalVersionAttribute)attributes[0]).InformationalVersion : "?";
        }

        // ------------------------------------------------------------------ MCP over stdio

        private static int Serve()
        {
            UTF8Encoding utf8 = new UTF8Encoding(false);
            TextReader input = new StreamReader(Console.OpenStandardInput(), utf8);
            StreamWriter writer = new StreamWriter(Console.OpenStandardOutput(), utf8);
            writer.NewLine = "\n";
            writer.AutoFlush = true;
            output = writer;
            Log("started, version " + Version());
            string line;
            while ((line = input.ReadLine()) != null)
            {
                if (line.Trim().Length == 0) continue;
                if (line.Contains("\"tools/call\""))
                {
                    // a tool call can wait for SOLIDWORKS up to a minute: pings and other requests are answered meanwhile
                    string message = line;
                    System.Threading.Interlocked.Increment(ref pending);
                    System.Threading.ThreadPool.QueueUserWorkItem(delegate
                    {
                        try { string reply = HandleMessage(message); if (reply != null) Send(reply); }
                        catch (Exception ex) { Log("call failed: " + ex.Message); }
                        finally { System.Threading.Interlocked.Decrement(ref pending); }
                    });
                    continue;
                }
                string answer = HandleMessage(line);
                if (answer != null) Send(answer);
            }
            for (int i = 0; i < 600 && System.Threading.Interlocked.Read(ref pending) > 0; i++) System.Threading.Thread.Sleep(100);
            Log("stdin closed, exiting");
            return 0;
        }

        private static long pending;

        private static void Send(string json)
        {
            lock (outputLock) output.WriteLine(json);
        }

        private static void Log(string message)
        {
            try { Console.Error.WriteLine("[cutoptimizer-mcp] " + message); } catch { }
        }

        /// <summary>One JSON-RPC message (or batch) → the reply line, or null for notifications. Public for the probes.</summary>
        public static string HandleMessage(string line)
        {
            object parsed;
            if (!MiniJson.TryParse(line, out parsed)) return MiniJson.Write(Error(null, -32700, "Parse error"));
            List<object> batch = parsed as List<object>;
            if (batch != null)
            {
                List<object> replies = new List<object>();
                foreach (object item in batch)
                {
                    Dictionary<string, object> reply = HandleRequest(MiniJson.AsObject(item));
                    if (reply != null) replies.Add(reply);
                }
                return replies.Count == 0 ? null : MiniJson.Write(replies);
            }
            Dictionary<string, object> single = HandleRequest(MiniJson.AsObject(parsed));
            return single == null ? null : MiniJson.Write(single);
        }

        private static Dictionary<string, object> HandleRequest(Dictionary<string, object> request)
        {
            if (request == null) return Error(null, -32600, "Invalid Request");
            object id;
            bool isRequest = request.TryGetValue("id", out id);
            string method = MiniJson.GetString(request, "method");
            if (method == null) return isRequest ? Error(id, -32600, "Invalid Request") : null;   // a response from the client: ignored
            object rawParams;
            Dictionary<string, object> parameters = request.TryGetValue("params", out rawParams) ? MiniJson.AsObject(rawParams) : null;
            if (parameters == null) parameters = new Dictionary<string, object>();
            if (!isRequest) return null;   // notifications/initialized, notifications/cancelled …
            try
            {
                switch (method)
                {
                    case "initialize": return Result(id, Initialize(parameters));
                    case "ping": return Result(id, new Dictionary<string, object>());
                    case "tools/list":
                        {
                            Dictionary<string, object> list = new Dictionary<string, object>();
                            list["tools"] = Tools();
                            return Result(id, list);
                        }
                    case "tools/call": return Result(id, CallTool(parameters));
                    case "resources/list": { Dictionary<string, object> r = new Dictionary<string, object>(); r["resources"] = new List<object>(); return Result(id, r); }
                    case "prompts/list": { Dictionary<string, object> r = new Dictionary<string, object>(); r["prompts"] = new List<object>(); return Result(id, r); }
                    default: return Error(id, -32601, "Method not found: " + method);
                }
            }
            catch (Exception ex)
            {
                return Error(id, -32603, ex.Message);
            }
        }

        private static Dictionary<string, object> Initialize(Dictionary<string, object> parameters)
        {
            string requested = MiniJson.GetString(parameters, "protocolVersion");
            string version = Protocols[0];
            foreach (string known in Protocols) if (known == requested) version = known;
            Dictionary<string, object> result = new Dictionary<string, object>();
            result["protocolVersion"] = version;
            Dictionary<string, object> capabilities = new Dictionary<string, object>();
            Dictionary<string, object> tools = new Dictionary<string, object>();
            tools["listChanged"] = false;
            capabilities["tools"] = tools;
            result["capabilities"] = capabilities;
            Dictionary<string, object> info = new Dictionary<string, object>();
            info["name"] = ServerName;
            info["title"] = "CutOptimizer for SOLIDWORKS";
            info["version"] = Version();
            result["serverInfo"] = info;
            result["instructions"] =
                "CutOptimizer is a SOLIDWORKS add-in for cutting plans: 1D bar cutting of weldment profiles, 2D sheet nesting, " +
                "material specification (bill of materials) and laser DXF. Work order: get_status → load_model (loads the model " +
                "the user has active in SOLIDWORKS) → get_pieces / get_result → change stock, sheet formats, settings or exclude " +
                "pieces → optimize → export_report / export_laser_dxf. All lengths are millimetres. The tools never save SOLIDWORKS " +
                "models; only set_cut_list_properties and apply_property_rules / revert_property_changes (after a preview the user agreed to) " +
                "change properties of open models (cut-list Description / weight, drawing numbers, file properties). " +
                "Stock, sheet formats and settings changes are saved in CutOptimizer's settings, so tell the " +
                "user what you changed. Ask before overwriting files. SOLIDWORKS with the CutOptimizer add-in must be running.";
            return result;
        }

        private static List<object> toolsCache;

        public static List<object> Tools()
        {
            if (toolsCache != null) return toolsCache;
            using (Stream stream = typeof(McpProgram).Assembly.GetManifestResourceStream("CutOptimizerMcp.tools.json"))
            {
                if (stream == null) throw new InvalidOperationException("tools.json is missing from the exe.");
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    toolsCache = MiniJson.AsArray(MiniJson.Parse(reader.ReadToEnd()));
            }
            return toolsCache;
        }

        private static bool KnownTool(string name)
        {
            foreach (object tool in Tools())
                if (MiniJson.GetString(MiniJson.AsObject(tool), "name") == name) return true;
            return false;
        }

        private static Dictionary<string, object> CallTool(Dictionary<string, object> parameters)
        {
            string name = MiniJson.GetString(parameters, "name");
            if (name == null || !KnownTool(name)) return ToolText("Unknown tool '" + name + "'.", true);
            object rawArgs;
            Dictionary<string, object> arguments = parameters.TryGetValue("arguments", out rawArgs) ? MiniJson.AsObject(rawArgs) : null;
            if (arguments == null) arguments = new Dictionary<string, object>();
            string error;
            object result = CallAddin(name, arguments, out error);
            if (error != null) return ToolText(error, true);
            return ToolText(MiniJson.Write(result), false);
        }

        private static Dictionary<string, object> ToolText(string text, bool isError)
        {
            Dictionary<string, object> content = new Dictionary<string, object>();
            content["type"] = "text";
            content["text"] = text;
            Dictionary<string, object> result = new Dictionary<string, object>();
            result["content"] = new List<object> { content };
            result["isError"] = isError;
            return result;
        }

        private static Dictionary<string, object> Result(object id, object result)
        {
            Dictionary<string, object> reply = new Dictionary<string, object>();
            reply["jsonrpc"] = "2.0";
            reply["id"] = id;
            reply["result"] = result;
            return reply;
        }

        private static Dictionary<string, object> Error(object id, int code, string message)
        {
            Dictionary<string, object> error = new Dictionary<string, object>();
            error["code"] = code;
            error["message"] = message;
            Dictionary<string, object> reply = new Dictionary<string, object>();
            reply["jsonrpc"] = "2.0";
            reply["id"] = id;
            reply["error"] = error;
            return reply;
        }

        // ------------------------------------------------------------------ the pipe of the add-in

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WIN32_FIND_DATA
        {
            public uint dwFileAttributes;
            public System.Runtime.InteropServices.ComTypes.FILETIME ftCreationTime, ftLastAccessTime, ftLastWriteTime;
            public uint nFileSizeHigh, nFileSizeLow, dwReserved0, dwReserved1;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string cFileName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)] public string cAlternateFileName;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindFirstFile(string fileName, out WIN32_FIND_DATA data);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool FindNextFile(IntPtr handle, out WIN32_FIND_DATA data);

        [DllImport("kernel32.dll")]
        private static extern bool FindClose(IntPtr handle);

        /// <summary>Pipes of running CutOptimizer add-ins in this Windows session, newest SOLIDWORKS first
        /// (override: environment variable CUTOPTIMIZER_PIPE).</summary>
        public static List<string> FindPipes()
        {
            List<string> names = new List<string>();
            string forced = System.Environment.GetEnvironmentVariable("CUTOPTIMIZER_PIPE");
            if (!String.IsNullOrEmpty(forced)) { names.Add(forced); return names; }
            if (System.Environment.OSVersion.Platform != PlatformID.Win32NT) return names;   // Linux / macOS (registry checks in a container): no SOLIDWORKS
            string prefix = PipePrefix + Process.GetCurrentProcess().SessionId.ToString(CultureInfo.InvariantCulture) + ".";
            WIN32_FIND_DATA data;
            IntPtr handle = FindFirstFile(@"\\.\pipe\*", out data);
            if (handle == new IntPtr(-1)) return names;
            try
            {
                do
                {
                    if (data.cFileName != null && data.cFileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) names.Add(data.cFileName);
                }
                while (FindNextFile(handle, out data));
            }
            finally { FindClose(handle); }
            names.Sort(delegate(string a, string b) { return StartTime(b).CompareTo(StartTime(a)); });
            return names;
        }

        private static DateTime StartTime(string pipe)
        {
            try
            {
                int pid = Int32.Parse(pipe.Substring(pipe.LastIndexOf('.') + 1), CultureInfo.InvariantCulture);
                return Process.GetProcessById(pid).StartTime;
            }
            catch { return DateTime.MinValue; }
        }

        /// <summary>Sends one call to the add-in. Returns the result, or null with the error text for the agent.</summary>
        public static object CallAddin(string tool, Dictionary<string, object> arguments, out string error)
        {
            error = null;
            List<string> pipes = FindPipes();
            if (pipes.Count == 0)
            {
                error = "CutOptimizer is not running: start SOLIDWORKS with the CutOptimizer add-in (Tools > Add-Ins)" +
                    (AgentsAllowed() ? "." : ", and switch on \"Allow AI agents (MCP)\" in CutOptimizer Settings > General.");
                return null;
            }
            try
            {
                using (NamedPipeClientStream pipe = new NamedPipeClientStream(".", pipes[0], PipeDirection.InOut))
                {
                    pipe.Connect(5000);
                    UTF8Encoding utf8 = new UTF8Encoding(false);
                    StreamWriter writer = new StreamWriter(pipe, utf8, 65536, true);
                    writer.NewLine = "\n";
                    StreamReader reader = new StreamReader(pipe, utf8, false, 65536, true);
                    Dictionary<string, object> request = new Dictionary<string, object>();
                    request["id"] = System.Threading.Interlocked.Increment(ref nextPipeId);
                    request["tool"] = tool;
                    request["args"] = arguments;
                    request["wait_seconds"] = 50;
                    writer.WriteLine(MiniJson.Write(request));
                    writer.Flush();
                    string line = reader.ReadLine();
                    if (line == null) { error = "CutOptimizer closed the connection (SOLIDWORKS may have been closed)."; return null; }
                    Dictionary<string, object> response = MiniJson.AsObject(MiniJson.Parse(line));
                    if (response == null) { error = "Unreadable answer from CutOptimizer."; return null; }
                    if (MiniJson.GetBool(response, "ok", false))
                    {
                        object result;
                        response.TryGetValue("result", out result);
                        if (pipes.Count > 1)
                        {
                            Dictionary<string, object> dict = result as Dictionary<string, object>;
                            if (dict != null && tool == "get_status") dict["solidworks_instances"] = pipes.Count;
                        }
                        return result;
                    }
                    error = MiniJson.GetString(response, "error") ?? "CutOptimizer reported an error.";
                    return null;
                }
            }
            catch (TimeoutException)
            {
                error = "CutOptimizer does not answer (SOLIDWORKS is busy or shows a dialog). Try again in a moment.";
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                error = "Access to CutOptimizer was denied: SOLIDWORKS runs as another user or as administrator.";
                return null;
            }
            catch (IOException ex)
            {
                error = "Connection to CutOptimizer failed: " + ex.Message;
                return null;
            }
        }

        private static int CallOnce(string tool, string json)
        {
            Dictionary<string, object> arguments = MiniJson.AsObject(MiniJson.Parse(json));
            if (arguments == null) { Console.Error.WriteLine("The arguments must be a JSON object."); return 1; }
            string error;
            object result = CallAddin(tool, arguments, out error);
            if (error != null) { Console.Error.WriteLine(error); return 3; }
            Console.OutputEncoding = new UTF8Encoding(false);
            Console.WriteLine(Pretty(result, 0));
            return 0;
        }

        // ------------------------------------------------------------------ switch and client configuration

        public static bool AgentsAllowed()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AgentsKey))
                {
                    object value = key == null ? null : key.GetValue("Enabled");
                    return value is int && (int)value != 0;
                }
            }
            catch { return false; }
        }

        private static void SetAgents(bool enabled)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AgentsKey))
                key.SetValue("Enabled", enabled ? 1 : 0, RegistryValueKind.DWord);
        }

        private static int PrintStatus()
        {
            Console.WriteLine("CutOptimizer MCP " + Version() + " - " + typeof(McpProgram).Assembly.Location);
            Console.WriteLine("AI agents allowed: " + (AgentsAllowed() ? "yes" : "no"));
            List<string> pipes = FindPipes();
            Console.WriteLine("CutOptimizer in SOLIDWORKS: " + (pipes.Count == 0 ? "not running" : String.Join(", ", pipes.ToArray())));
            foreach (string file in ConfigFiles(true, true))
                Console.WriteLine(file + ": " + (File.Exists(file) && File.ReadAllText(file).Contains("\"" + ServerName + "\"") ? "registered" : "not registered"));
            return 0;
        }

        /// <summary>Config files of the AI clients that are installed (their folder exists).</summary>
        public static List<string> ConfigFiles(bool claude, bool cursor)
        {
            List<string> files = new List<string>();
            string roaming = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            string local = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            if (claude)
            {
                // Newer Claude Desktop keeps its data in %LOCALAPPDATA%\Claude-Data\<install id>\ and leaves only a
                // ".user-data-left.*" marker in the old folders. When that folder exists, the old folders are used only
                // if they still hold a config file, so no config is written where Claude Desktop does not read it.
                string dataRoot = Path.Combine(local, "Claude-Data");
                bool moved = false;
                if (Directory.Exists(dataRoot))
                {
                    foreach (string data in Directory.GetDirectories(dataRoot))
                    {
                        string config = Path.Combine(data, "claude_desktop_config.json");
                        if (File.Exists(config) || File.Exists(Path.Combine(data, "Local State")) || File.Exists(Path.Combine(data, "config.json")))
                        {
                            files.Add(config);
                            moved = true;
                        }
                    }
                }
                List<string> old = new List<string>();
                old.Add(Path.Combine(roaming, "Claude"));
                // Claude Desktop installed from the Microsoft Store / MSIX keeps its roaming data in the package folder
                string packages = Path.Combine(local, "Packages");
                if (Directory.Exists(packages))
                    foreach (string package in Directory.GetDirectories(packages, "Claude_*"))
                        old.Add(Path.Combine(package, @"LocalCache\Roaming\Claude"));
                foreach (string folder in old)
                {
                    if (!Directory.Exists(folder)) continue;
                    string config = Path.Combine(folder, "claude_desktop_config.json");
                    bool left = Directory.GetFiles(folder, ".user-data-left.*").Length > 0;
                    if (File.Exists(config) || (!moved && !left)) files.Add(config);
                }
            }
            if (cursor)
            {
                string folder = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), ".cursor");
                if (Directory.Exists(folder)) files.Add(Path.Combine(folder, "mcp.json"));
            }
            return files;
        }

        private static int Setup(bool claude, bool cursor)
        {
            SetAgents(true);
            Console.WriteLine("AI agents allowed (CutOptimizer Settings > General).");
            List<string> files = ConfigFiles(claude, cursor);
            if (files.Count == 0)
            {
                Console.WriteLine(claude ? "Claude Desktop was not found for this Windows user; nothing else to do." : "Cursor was not found for this Windows user.");
                return 0;
            }
            int failed = 0;
            string exe = typeof(McpProgram).Assembly.Location;
            foreach (string file in files)
            {
                string message;
                if (UpdateConfig(file, exe, out message)) Console.WriteLine(file + ": " + message);
                else { Console.Error.WriteLine(file + ": " + message); failed++; }
            }
            return failed == 0 ? 0 : 4;
        }

        private static int Remove()
        {
            int failed = 0;
            foreach (string file in ConfigFiles(true, true))
            {
                string message;
                if (UpdateConfig(file, null, out message)) Console.WriteLine(file + ": " + message);
                else { Console.Error.WriteLine(file + ": " + message); failed++; }
            }
            return failed == 0 ? 0 : 4;
        }

        /// <summary>Adds (exe != null) or removes the "cutoptimizer" entry of mcpServers; other content is kept.
        /// A file that cannot be read as JSON is not touched. Public for the probes.</summary>
        public static bool UpdateConfig(string file, string exe, out string message)
        {
            Dictionary<string, object> root;
            string original = null;
            if (File.Exists(file))
            {
                original = File.ReadAllText(file, Encoding.UTF8);
                object parsed;
                if (original.Trim().Length == 0) root = new Dictionary<string, object>();
                else if (!MiniJson.TryParse(original, out parsed) || (root = MiniJson.AsObject(parsed)) == null)
                {
                    message = "not changed - the file is not valid JSON; add the entry by hand (docs/mcp.md).";
                    return false;
                }
            }
            else
            {
                if (exe == null) { message = "nothing to remove."; return true; }
                root = new Dictionary<string, object>();
            }
            object rawServers;
            Dictionary<string, object> servers = root.TryGetValue("mcpServers", out rawServers) ? MiniJson.AsObject(rawServers) : null;
            if (exe == null)
            {
                if (servers == null || !servers.ContainsKey(ServerName)) { message = "nothing to remove."; return true; }
                servers.Remove(ServerName);
            }
            else
            {
                if (servers == null)
                {
                    if (rawServers != null) { message = "not changed - \"mcpServers\" is not an object."; return false; }
                    servers = new Dictionary<string, object>();
                    root["mcpServers"] = servers;
                }
                Dictionary<string, object> entry = new Dictionary<string, object>();
                entry["command"] = exe;
                entry["args"] = new List<object>();
                servers[ServerName] = entry;
            }
            string text = Pretty(root, 0) + "\n";
            if (original != null && text == original) { message = "already up to date."; return true; }
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            if (original != null)
            {
                string backup = file + ".cutoptimizer.bak";
                File.WriteAllText(backup, original, new UTF8Encoding(false));
            }
            string temp = file + ".tmp";
            File.WriteAllText(temp, text, new UTF8Encoding(false));
            if (File.Exists(file)) File.Replace(temp, file, null);
            else File.Move(temp, file);
            message = exe == null ? "removed \"" + ServerName + "\"." : "added \"" + ServerName + "\" (restart the AI client to load it).";
            return true;
        }

        /// <summary>Indented JSON (2 spaces) for config files people read.</summary>
        public static string Pretty(object value, int depth)
        {
            Dictionary<string, object> dict = value as Dictionary<string, object>;
            List<object> list = value as List<object>;
            string indent = new string(' ', 2 * (depth + 1)), close = new string(' ', 2 * depth);
            if (dict != null)
            {
                if (dict.Count == 0) return "{}";
                StringBuilder sb = new StringBuilder("{\n");
                int i = 0;
                foreach (KeyValuePair<string, object> pair in dict)
                {
                    sb.Append(indent).Append(MiniJson.Write(pair.Key)).Append(": ").Append(Pretty(pair.Value, depth + 1));
                    sb.Append(++i < dict.Count ? ",\n" : "\n");
                }
                return sb.Append(close).Append('}').ToString();
            }
            if (list != null)
            {
                if (list.Count == 0) return "[]";
                StringBuilder sb = new StringBuilder("[\n");
                for (int i = 0; i < list.Count; i++)
                    sb.Append(indent).Append(Pretty(list[i], depth + 1)).Append(i + 1 < list.Count ? ",\n" : "\n");
                return sb.Append(close).Append(']').ToString();
            }
            return MiniJson.Write(value);
        }
    }
}
