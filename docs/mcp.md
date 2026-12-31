# CutOptimizer and AI agents (MCP)

From version 2.8, an AI assistant on your computer can work with CutOptimizer for you: load the model you have open in SOLIDWORKS, look at the cutting plan, exclude profiles, change the bar stock and the sheet formats, change the cutting settings and export the reports and the laser DXF. It uses the **Model Context Protocol (MCP)**, which Claude Desktop, Claude Code, Cursor and other AI clients support.

Example requests:

- *"Load the model, leave out all the RHS 40x40x3 pieces and give me the material specification as a PDF in German."*
- *"Sheets cost 1.11 €/kg and galvanizing is not known yet. Put the prices in, show the cost summary on the report and tell me what has no price."*
- *"Add the standard sheet formats for 2, 3 and 5 mm, use guillotine cuts and tell me how many sheets I need."*
- *"We have 6 bars of IPE 160, 6 m, in stock. Add them, optimise again and export the laser DXF into the project folder."*
- *"List the purchased parts without a manufacturer or article number, look them up in the manufacturers' catalogues and show me what you would fill in."*

## What the agent can and cannot do

- The agent **never opens or saves a SOLIDWORKS model**. It works on what you see in the CutOptimizer task pane.
  The only changes to models (v2.9) are custom properties: `set_cut_list_properties` (cut-list *Description*, weight link,
  folder name) and `apply_property_rules` / `revert_property_changes` (drawing numbers and file properties from rules).
  They write only when you allowed it (*Settings → General → AI agents → Agents may write properties into the open models*,
  off by default) and after you agreed to the previewed list. You save the models yourself. The old values of every
  property write are kept in `%APPDATA%\CutOptimizer\undo\` (`revert_property_changes`, *Undo last write* in the dialog).
- Changes to the bar stock, sheet stock and cutting settings are **saved in CutOptimizer's settings**, the same as when you change them yourself. Excluding pieces is temporary and lasts until the next load.
- Purchased parts (v2.11): what the agent writes with `set_purchased_parts` is **remembered for those parts in every project**, the same as a value you type on the Components tab (and shared with the other computers when the shared stock folder is set). It first answers with a preview; ask the assistant to say where it found each value. The values appear in blue, so you see what was not read from the model. CutOptimizer itself never goes online for this: the assistant looks things up with its own web access.
- Exports need an active licence or trial. During the trial, exports carry the TRIAL watermark, the same as exports you make yourself.
- The agent does not replace an existing file unless it says so (`overwrite`). It is good practice to ask the assistant to confirm before it overwrites anything.
- Every action of the agent is written to `%APPDATA%\CutOptimizer\agent_log.txt` (*Settings → General → AI agents → Open log*). The status line of the task pane shows what the agent is doing.
- The connection is local only. It uses a named pipe that only your Windows user can open, with no network port.

## Setting it up

1. **Allow AI agents:** *CutOptimizer → Settings (⚙) → General → AI agents (MCP) → Allow AI agents …*. The switch is off by default. You can turn it off again at any time, and it takes effect immediately.
2. **Connect your AI client.** The MCP server is `CutOptimizerMcp.exe` in the installation folder (normally `C:\Program Files\CutOptimizer\`).

### Claude Desktop

The easiest way is the setup option **Connect CutOptimizer with Claude Desktop**. It switches agents on and adds CutOptimizer to Claude Desktop for the Windows user who runs the setup. You can do the same later from a command prompt:

```
"C:\Program Files\CutOptimizer\CutOptimizerMcp.exe" --setup-claude
```

Then quit Claude Desktop completely (tray icon → Quit) and start it again. *cutoptimizer* appears in the connector list (the tools menu in the chat box).

To do it by hand, open *Claude Desktop → Settings → Developer → Edit Config* and add the entry below. Depending on the version, the file is `%LOCALAPPDATA%\Claude-Data\<id>\claude_desktop_config.json` (current versions), `%APPDATA%\Claude\claude_desktop_config.json` or, for older Microsoft Store versions, `%LOCALAPPDATA%\Packages\Claude_…\LocalCache\Roaming\Claude\claude_desktop_config.json`.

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

### Claude Code

```
claude mcp add cutoptimizer -- "C:\Program Files\CutOptimizer\CutOptimizerMcp.exe"
```

### Cursor

`"C:\Program Files\CutOptimizer\CutOptimizerMcp.exe" --setup-cursor` writes the same entry to `%USERPROFILE%\.cursor\mcp.json`. You can also add it by hand under *Settings → MCP*.

### Other MCP clients

Any client that can start a local (stdio) MCP server works: command `CutOptimizerMcp.exe`, no arguments.

### Removing

`CutOptimizerMcp.exe --remove` removes the *cutoptimizer* entry from the Claude Desktop and Cursor configurations and keeps everything else. Uninstalling CutOptimizer does the same. `--disable` switches agents off.

## Tools

All lengths are in millimetres, even when CutOptimizer shows inches.

| Tool | What it does |
|---|---|
| `get_status` | Version, licence, the active SOLIDWORKS document, the loaded model, whether the result is current, shared stock (`stock_storage`); v2.15: `body_check` (bodies in the model = pieces + plates + purchased + excluded + unclassified, purchased = all solid bodies of the purchased parts, with a `warning` when something is left over). For an imported STEP model `load_model` / `get_result` also give `step_check` (v2.19): pieces that match the body, pieces with holes or cut-outs, pieces to check with the reason, and pieces without a material (counted as steel). Rolled, bent and machined parts are in `unclassified_bodies` with `mass_kg_each`: they are not in the cutting plan and need a price of their own |
| `load_model` | Loads the active part or assembly (like *Load model*) and computes the cutting plan; v2.16: when purchased items or quantities typed by hand are saved for a model file that no longer exists (renamed or moved) the answer has a `warning` and `saved_items_of_missing_model`; `take_over_items_from` copies them after you agree; v2.21: `piece_allowances` says how many machining allowances per piece were carried over and which pieces were not found or not clear |
| `get_pieces` | Profile pieces (id, profile, material, length, angles, quantity) and plates; `angle1b_deg` / `angle2b_deg` = the second cut of an end made of two cuts (e.g. 0 and 40); v2.21: `allowance_mm` for a piece with its own machining allowance |
| `set_pieces` | Exclude, include, or set the quantity of pieces (by id, profile, material; `*` = wildcard); v2.15: `reason` for excluded pieces, printed at the end of the material specification; v2.21: `set_allowance` with `allowance_mm` (0 to 200, replaces the general allowance, 0 = as in the model) and `clear_allowance`; kept for the model, unlike the other changes |
| `get_stock` / `set_stock` | Bar stock: add, update, remove, set aside and put back (with a shared stock in a network folder: `storage`, merged with the other computers, read-only while the folder cannot be reached); v2.13: `heat` and `certificate` (PDF of the certificate 3.1) per row; v2.17: price per bar (`cost` = `price_per_bar`) or per kg (`price_per_kg`), the other one is worked out from the mass, `price_basis` says which one was typed |
| `get_sheet_stock` / `set_sheet_stock` | Sheet stock rows (v2.13: `heat`, `certificate` on update); v2.17: `price_per_kg` or `price_per_sheet` per row, a row without a thickness and with a price per kg applies to all thicknesses; `price_per_kg_all` writes one price per kg to every purchase row |
| `add_sheet_formats` | Standard metric or US formats, or your own sizes, per thickness and material; v2.17: `price_per_kg` for the added rows, rows that were there already are named in `skipped_existing` |
| `get_settings` / `set_settings` | Kerf, allowance, minimum remnant, cut angles, number of assemblies, sheet gap and margin, cutting method (contour, rectangles, guillotine), offcuts, common-line cuts, detection mode, report language; v2.15: narrow plates from a sheet or flat bar (`narrow_plates`, `narrow_plate_ratio`), purchased goods with prices (`show_purchased_prices`, `vat_percent`); v2.17: prices on the report (`show_material_prices`, `show_cost_recap`, `show_galvanizing`, `report_without_prices`), hot-dip galvanizing (`galvanizing_price_per_kg`, empty = unknown, `galvanizing_minimum`), `cost_note`, `price_date`, `price_source`; `currency` is read only; v2.21: `revision` of the loaded model (printed as *Rev 1*, added to the default file names); v2.22: `saw_bundles`, bars cut at once by profile, e.g. `{"SQ 16": 6}` (only the named profiles change, 1 or null = bar by bar) |
| `optimize` | Computes the cutting plan again |
| `get_result` | Bars per profile with utilisation and waste, remnants, unassigned pieces (v2.19: with `reason` and `longest_bar_mm`), sheets with utilisation; `details` lists every cutting pattern (v2.23: with traceability on also its `heat`, "" = not known yet); v2.17: unit price, price per kg and amount per bar and sheet row, and `costs` with the same amounts as the cost summary of the report (profiles, sheets, purchased goods, galvanizing, net, VAT, gross); `incomplete`, `incomplete_sums` and `unpriced` say when a price is missing |
| `export_report` | PDF (material specification and cutting plans) or Excel; folder, file name, language. With *Cutting plan on the phone* switched on (v2.10) the PDF result has `plan_on_phone` (the page address, never the key) or a `warning` when publishing failed and the PDF has no QR code; v2.17: `no_prices: true` writes the workshop report without a single price, the answer has `prices` (`none` or `shown`); v2.21: `audience: "outside"` writes the cut list for an outside workshop that buys its own material (finished lengths, both angles, quantities, mass, plates, bending list, purchased parts, changes; no cutting plan, stock, offcuts, prices or plan link), without stock and without an optimization, default name `<number>_<name>_cut_list` |
| `export_laser_dxf` | Laser DXF of all plates and sheet-metal parts, optionally with the PDF cutting list; `one_per_part` writes one DXF per part (thickness, material and quantity in the file name, one folder per thickness; v2.21: field `{rev}` in `file_name_template`) |
| `export_saw` | v2.10: DSTV NC1 files (default: folder `NC1` next to the model; header, AK, IK, BO, marking lines KO and the piece mark SI, `marking` overrides the Export menu switch for this call, `preview: true` also writes `NC1_preview.pdf` drawn back from the files) or the saw list CSV, or (v2.12, `format: "step"`) one STEP file per piece for a tube laser and `tube_laser_list.csv` (default folder `STEP`); counts of holes, cut-outs, outer contours, marked files and openings not written; v2.21: `warning` for pieces with their own machining allowance (NC1: extra at end 2; STEP: model length) |
| `export_drawings` | v2.14: workshop drawings of the profiles as one PDF, one sheet per distinct piece (views with holes, slots, cut-outs, notches, mitres and welded-part footprints, ordinate dimensions, overall length, end section, title block); `format` A4 / A3 / A2, folder / path / file name like `export_report`; returns sheets, scales, shortened views and pieces without geometry |
| `check_parts` | v2.13: manufacturability check of the plates and sheet metal against the workshop machines in the settings (open contours, small holes, holes near the edge or a bend, laser thickness, small parts, press length and force, die, short flanges, radius) with level, part, rule and text; the bend list per bent part (order, up/down, angle, radius, length, short flange, V die, force in t); `bend_list_pdf: true` also writes the bend list PDF |
| `read_certificate` | v2.13: heat numbers and certificate type (2.2 / 3.1 / 3.2) read from a certificate PDF by the OCR of Windows (`CutOptimizerOcr.exe`); changes nothing, the agent shows the result to the user before `set_stock` |
| `export_traceability` | v2.13: material traceability (EN 1090): PDF and Excel of which heat and certificate 3.1 every piece and plate was cut from, certificates copied into a `Certificates` folder; from the record kept when cutting is confirmed, otherwise a preview of the current plan |
| `get_cut_list_items` | Cut-list items with their *Description* and weight property; by default only the incomplete ones; `context: true` adds size, position in the part, openings and touching items so the agent can name them ("rename the weldment parts to something meaningful") (v2.9) |
| `set_cut_list_properties` | Preview, then (after you agree, with the switch on) write *Description*, optionally rename the cut-list folder, add the missing weight link; never saves (v2.9) |
| `get_model_tree` | Components of the open assembly in tree order with the drawing number the numbering would give and the current property values (v2.9) |
| `get_property_rules` / `set_property_rules` | Numbering (number of the top assembly, separator, sub-assembly suffix …) and the rules *property ← expression*, saved in CutOptimizer's settings (v2.9) |
| `apply_property_rules` | Preview, then (after you agree, with the switch on) write drawing numbers and rule values into the files; never saves (v2.9) |
| `revert_property_changes` | Puts back the values of the last write (v2.9) |
| `export_3d_preview` | One HTML file with the model in 3D; `file.html#p=<position>` shows that position in red, the rest grey (QR 3D preview, prototype) |
| `compare_revision` | What changed since the last export of the model: new / removed positions, quantities, lengths, angles, profiles, materials, plates and purchased parts, with before and after (v2.10); contours, holes, bends and cut directions, read first when needed, and what could not be checked (v2.21); compared with the last issued revision when there is one (`reference_revision`), plus `revision`, `last_issued_revision` and the history `issued_revisions` (label, date, author, reason, folder) |
| `import_project_info` | Project data (project number, customer, work order …) from an ERP / PDM / spreadsheet file (CSV, XLSX, XML, JSON): a preview of which column fills which field, then `apply: true` writes the ticked values into the Project tab; `row` picks the project of a multi-row file, `columns` changes the mapping (v2.10) |
| `get_purchased_parts` | v2.11: purchased parts of the Components tab with designation, article number, manufacturer, material, quality, finish, note and quantity; `sources` says where each catalogue value comes from (`property`, `name` = recognised in the file name, `model`, `typed`); supplier and price; `needs_check: true` lists only the rows whose data should be looked at or that contradict each other |
| `set_purchased_parts` | v2.11: fills in or corrects those rows (e.g. manufacturer and article number the assistant looked up in a catalogue) and adds / removes goods that are not in the model (`add_items`, `remove_ids`), also supplier, price and (v2.16) `web`, the page of the part that the links of the reports open. A preview with before and after unless `apply: true`; the values are remembered like the ones you type |

Loading a large assembly can take minutes. The tool then answers *running*, and the agent calls `get_status` until the result is there.

## Troubleshooting

`CutOptimizerMcp.exe --status` shows whether agents are allowed, whether CutOptimizer is running in SOLIDWORKS and in which client configurations it is registered.

| Message to the agent | Cause |
|---|---|
| *CutOptimizer is not running* | SOLIDWORKS is closed, or the add-in is not loaded (*Tools → Add-Ins*) |
| *AI agents are turned off* | The switch in *Settings → General* is off |
| *waiting for an open dialog* | A CutOptimizer window (settings, licence, …) is open in SOLIDWORKS: close it |
| *needs an active licence or trial* | Start the trial or activate the licence (*CutOptimizer → Licence*) |
| *Access … denied* | SOLIDWORKS runs as administrator or as another user, but the AI client does not |

If more than one SOLIDWORKS is running, the agent works with the one started last. A specific instance can be chosen with the environment variable `CUTOPTIMIZER_PIPE=CutOptimizer.Agent.<session>.<process id>`.

For scripts and tests you can make a single call from the command line, for example `CutOptimizerMcp.exe --call get_result "{\"details\":true}"`.

`CutOptimizerMcp.exe --upload-preview` is not for agents: the add-in starts it to send an encrypted 3D preview for QR codes when a
firewall rule blocks SOLIDWORKS itself from the internet. It reads the address and the licence token from its input (never from the
command line), sends only to https addresses and is the only network use of this program.
