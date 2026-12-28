# CutOptimizer plugin for Claude

Connects Claude to CutOptimizer, an add-in that turns the model open in SOLIDWORKS into a cutting plan for bars and sheets. Claude asks, CutOptimizer calculates: the plan comes from the add-in, not from the language model, so the same model and settings give the same result.

## What you need

- Windows 10 or 11 (64-bit) and SOLIDWORKS 2023 to 2026. The plugin does not work on macOS or Linux.
- CutOptimizer installed from [cadorix.com](https://cadorix.com). It is commercial software with a 7 day trial. The plugin and its server source are MIT licensed; the add-in is not.
- AI agents switched on in the add-in: CutOptimizer, Settings, General, AI agents (MCP). They are off by default.
- Claude Code or Cowork on the same computer. Local servers in plugins do not run in ordinary chats.

## Install

```
/plugin marketplace add cadorix/cutoptimizer
/plugin install cutoptimizer@cadorix
```

## Try it

Open a weldment or an assembly in SOLIDWORKS, then ask:

1. "How many bars do I need for this model, and what is left over?"
2. "Add the standard sheet formats for 2, 3 and 5 mm, optimise again and tell me how many sheets I need."
3. "We have 6 bars of IPE 160, 6 m, in stock. Use them first and give me the material list as a PDF."
4. "Which pieces have mitred ends, and in what order are they cut?"

## What the plugin contains

- `.mcp.json` starts `CutOptimizerMcp.exe`, which the CutOptimizer setup puts into `Program Files\CutOptimizer`. The program is not part of this plugin. Its source is in [mcp/](https://github.com/cadorix/cutoptimizer/tree/main/mcp).
- One skill, `cutting-plan`, with the order of work and the points where Claude has to ask you first.

## Data

- The server talks to the add-in through a named pipe that only your Windows user can open. It opens no network port.
- What Claude reads through the tools (part names, lengths, quantities, stock) becomes part of your conversation with Claude.
- The add-in itself goes online for the licence check. Online 3D previews and cutting plans on the phone upload encrypted files; you switch them on or off in the add-in. See the [privacy policy](https://api.cadorix.com/privacy).
- Models are never opened or saved. File properties are written only when you allowed it in the settings and agreed to the preview.

## Help

[All tools and troubleshooting](https://github.com/cadorix/cutoptimizer/blob/main/docs/mcp.md), [issues](https://github.com/cadorix/cutoptimizer/issues), licence@cadorix.com.

SOLIDWORKS is a registered trademark of Dassault Systèmes SolidWorks Corporation. CutOptimizer is an independent product and is not affiliated with or endorsed by Dassault Systèmes.
