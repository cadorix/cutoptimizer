---
name: cutting-plan
description: Use when the user asks how many bars or sheets to buy, or wants a cutting plan, material list, laser DXF or saw files for the model open in SOLIDWORKS, using the CutOptimizer tools.
---

# Cutting plan from the open model

CutOptimizer does the calculating. Never estimate bars, sheets, lengths or mass yourself: take every number from a tool result, so that the same model and settings give the same answer.

## Order of work

1. `get_status`. If CutOptimizer is not running, agents are switched off or a dialog is open, tell the user what to do (see below) and stop.
2. `load_model` loads the document that is active in SOLIDWORKS. The user opens it; the tools never open or save a model. If the answer says "running", call `get_status` until the result is there.
3. `get_result` for bars, sheets, utilisation and remnants. `get_pieces` when the user asks about single pieces.
4. If the user gives stock lengths, kerf, prices or sheet formats, change them with `set_stock`, `set_sheet_stock`, `add_sheet_formats` or `set_settings`, then call `optimize`.
5. Export only what was asked for: `export_report` (PDF or Excel), `export_laser_dxf`, `export_saw` (NC1, CSV or STEP), `export_drawings`.

## Before you change or write something

- Stock, sheet formats and settings are saved in the user's CutOptimizer. Say what you changed.
- Existing files are replaced only with `overwrite: true`. Ask first.
- `set_cut_list_properties` and `apply_property_rules` write properties into open models. Show the preview, and apply only after the user agrees. The user saves the model.
- `export_3d_preview` writes an HTML file on this computer. Reports and laser files with QR codes can also upload an encrypted preview when the user switched that on in the add-in; say so if they ask where the data goes.

## What to tell the user

- Start with the answer: bars per profile and length, sheets per thickness, and what is left over.
- Name what is missing: unassigned pieces and the reason, pieces without a material, bodies that were not classified, and every `warning` in a tool result.
- Lengths are millimetres unless the user works in inches.

## When a tool answers with an error

| Message | What the user does |
|---|---|
| CutOptimizer is not running | Start SOLIDWORKS and check that the add-in is on (Tools, Add-Ins) |
| AI agents are turned off | CutOptimizer, Settings, General, Allow AI agents |
| waiting for an open dialog | Close the CutOptimizer window that is open in SOLIDWORKS |
| needs an active licence or trial | Open CutOptimizer, Licence |
