@echo off
rem Builds CutOptimizerMcp.exe (MCP server for the CutOptimizer SOLIDWORKS add-in) with the C# compiler of .NET Framework 4.
rem Usage: mcp\build.cmd [output folder]   (default: mcp\bin)
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "OUTDIR=%~1"
if "%OUTDIR%"=="" set "OUTDIR=%~dp0bin"
if not exist "%OUTDIR%" mkdir "%OUTDIR%"
pushd "%~dp0"
"%CSC%" /nologo /target:exe /platform:anycpu /optimize+ /out:"%OUTDIR%\CutOptimizerMcp.exe" /reference:System.dll /reference:System.Core.dll /resource:tools.json,CutOptimizerMcp.tools.json CutOptimizerMcp.cs MiniJson.cs
set "RC=%ERRORLEVEL%"
popd
exit /b %RC%
