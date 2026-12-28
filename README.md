<p align="center"><img src="images/icon.png" width="96" alt="CutOptimizer icon"></p>

# CutOptimizer by Cadorix

Cutting plans straight from the SOLIDWORKS model: 1D bar cutting for weldment profiles, 2D sheet nesting, laser DXF, material specification, and an MCP server so AI agents can run all of it.

> **What is in this repository.** CutOptimizer is a commercial SOLIDWORKS add-in with a 7 day trial. Its source code is not here. This repository holds the open parts around it: the MCP server source (MIT), the translation files, the documentation, the changelog and the issue tracker.

| Cutting plan in the SOLIDWORKS task pane | Sheet nested by true contour |
|---|---|
| ![Task pane with the bar cutting plan and mitre cuts](images/task-pane-cutting-plan.png) | ![Sheet 2000 x 1000 mm nested by true contour, 76 % utilisation](images/sheet-nesting.jpg) |

| Material specification (PDF) | Laser DXF grouped by thickness |
|---|---|
| ![PDF material specification with profiles, sheets and purchased parts](images/material-specification.jpg) | ![Laser DXF with parts grouped by sheet thickness and QR codes for engraving](images/laser-dxf.jpg) |

## What the add-in does

- **Profiles (1D):** reads weldment cut lists or plain solid bodies (STEP imports too), groups identical pieces, and cuts them from purchased bars and remnants in stock. Mitre angles, kerf, allowance, minimum usable remnant, bent (rolled) profiles.
- **Sheets (2D):** nests plates and sheet metal parts by true contour, as rectangles, or with guillotine cuts for panel saws and shears. Several sheet formats, remnants of any shape, defects on a sheet.
- **Laser DXF:** real contours in mm 1:1, bend lines and engraving on their own layers, one DXF grouped by thickness or one clean DXF per part, optional PDF cutting list.
- **Saw files:** saw list as CSV and DSTV NC1 files with holes, cut-outs and marking.
- **Workshop drawings of profiles:** one PDF sheet per piece with views, holes, cut-outs, mitres, dimensions and a title block, drawn from the model without a SOLIDWORKS drawing.
- **Reports:** material specification and cutting plans as PDF and Excel, in 15 languages, with your company header and project data.
- **Purchased parts:** Toolbox detection, bolts, nuts and washers with grade and coating, bearings, manufacturer and article number read from catalogue models (CADENAS, TraceParts) and remembered across projects, supplier and price.
- **Stock:** bars and sheets with remnants, import from CSV or Excel, shared stock in a network folder.
- **Material traceability (EN 1090):** heat and certificate type (2.2 / 3.1 / 3.2) per stock row, read from the certificate PDF, carried to remnants, written per model as PDF and Excel; rules for EN 1090, PED and ASME.
- **Manufacturability check and bend list:** plates and sheet metal parts checked against your laser and press brake, with a bend list PDF for the press.
- **AI agents:** 32 MCP tools for Claude Desktop, Claude Code, Cursor and any other MCP client.

The full description is in the [user manual](docs/manual.md). What changed in each version is in the [changelog](CHANGELOG.md).

## Requirements and install

- 64-bit Windows 10 or 11, SOLIDWORKS 2023, 2024, 2025 or 2026 (developed and tested on 2026), .NET Framework 4.8.
- Download the setup from [cadorix.com](https://cadorix.com). Without a licence the add-in loads models, shows every result and writes the cut list, the bars to order and the parts check to Excel and one DXF per part, free.
- The first export that needs a licence starts a 7 day trial with full function. Trial exports carry a TRIAL watermark. After the trial the other exports need a subscription.

## MCP server for AI agents

`CutOptimizerMcp.exe` is a local stdio MCP server. It forwards every tool call over a named pipe to the add-in running inside SOLIDWORKS. It has no logic of its own and opens no network port. It is installed with the add-in, so you do not need to build it.

```
claude mcp add cutoptimizer -- "C:\Program Files\CutOptimizer\CutOptimizerMcp.exe"
```

Or install the Claude Code plugin from this repository, which adds the server and a short guide for Claude ([what it contains](plugins/cutoptimizer/README.md)):

```
/plugin marketplace add cadorix/cutoptimizer
/plugin install cutoptimizer@cadorix
```

Claude Desktop, Cursor and other clients:

```json
{
  "mcpServers": {
    "cutoptimizer": {
      "command": "C:\\Program Files\\CutOptimizer\\CutOptimizerMcp.exe",
      "args": []
    }
  }
}
```

Example requests:

- "Load the model, leave out all the RHS 40x40x3 pieces and give me the material specification as a PDF in German."
- "Add the standard sheet formats for 2, 3 and 5 mm, use guillotine cuts and tell me how many sheets I need."
- "We have 6 bars of IPE 160, 6 m, in stock. Add them, optimise again and export the laser DXF."

| Tools | Purpose |
|---|---|
| `get_status`, `load_model` | State of the add-in, load the active part or assembly |
| `get_pieces`, `set_pieces` | Profile pieces and plates, exclude or change quantities |
| `get_stock`, `set_stock`, `get_sheet_stock`, `set_sheet_stock`, `add_sheet_formats` | Bar and sheet stock |
| `get_settings`, `set_settings`, `optimize`, `get_result` | Cutting settings and the cutting plan |
| `export_report`, `export_laser_dxf`, `export_saw`, `export_drawings`, `export_3d_preview` | PDF, Excel, laser DXF, NC1, CSV, workshop drawings, 3D preview |
| `get_cut_list_items`, `set_cut_list_properties` | Cut-list descriptions and weight links |
| `get_model_tree`, `get_property_rules`, `set_property_rules`, `apply_property_rules`, `revert_property_changes` | Drawing numbers and file properties from rules |
| `compare_revision`, `import_project_info` | Changes since the last export, project data from ERP files |

The agent never opens or saves a SOLIDWORKS model. Agents are off until you allow them in the settings, and every call is logged. Set-up for each client, all tools and troubleshooting: [docs/mcp.md](docs/mcp.md). Tool schemas: [mcp/tools.json](mcp/tools.json).

The server needs the add-in running in SOLIDWORKS with an active trial or subscription.

The server is listed on Glama, where you can browse its tools:

[![cadorix/cutoptimizer MCP server](https://glama.ai/mcp/servers/cadorix/cutoptimizer/badges/score.svg)](https://glama.ai/mcp/servers/cadorix/cutoptimizer)

### Building the server from source

The source is in [mcp/](mcp/). It needs only the C# compiler that ships with Windows (.NET Framework 4):

```
mcp\build.cmd
```

The [Dockerfile](Dockerfile) builds the same source with Mono on Linux. That is enough to start the server and list its tools (registries and CI use it). The tools themselves need Windows with SOLIDWORKS.

## Translations

Six languages are built in (English, German, French, Italian, Spanish, Croatian). Nine more come from the plain text files in [lang/](lang/): Polish, Czech, Portuguese, Turkish, Russian, Chinese Simplified, Chinese Traditional, Japanese and Korean.

Corrections and new languages are welcome as pull requests. You can test a file without a build by putting it in `%APPDATA%\CutOptimizer\lang\`. See [docs/translations.md](docs/translations.md).

## Bugs and ideas

Open an [issue](../../issues). For a bug, add the CutOptimizer version, the SOLIDWORKS version and, if you can, a small model that shows it. Please do not attach customer models or licence keys. For licence and payment questions write to licence@cadorix.com.

## Licence

The contents of this repository (MCP server source, translation files, documentation) are under the [MIT licence](LICENSE). The CutOptimizer add-in itself is proprietary software under its own end user licence agreement, shown by the setup program.

SOLIDWORKS is a registered trademark of Dassault Systèmes SolidWorks Corporation. CutOptimizer is an independent product and is not affiliated with or endorsed by Dassault Systèmes.
