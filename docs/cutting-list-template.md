# Your own cutting list sheet (DXF template)

Since v2.6 the PDF cutting list that the laser DXF export writes can use **your own drawing sheet** instead of the
built-in ISO frame and title block. You draw the frame and title block once in any CAD program, save it as DXF and load it
in *Settings → Company & appearance → Cutting list sheet (laser PDF)*. CutOptimizer places the parts and the parts list on
it and fills in the texts. The sheet belongs to the **company preset** in use, so every company can have its own.

## Quick start

1. *Settings → Company & appearance → Save example…* writes the built-in sheet as a DXF (in the paper size last used in the
   laser export). Every text in its title block is a placeholder such as `{ProjectName}`.
2. Open it in your CAD, change what you like (lines, texts, your own fields), keep millimetres and 1:1, save as DXF.
3. *Load DXF…* checks the file and shows the paper size and the fields it found. *Save* keeps a copy in the settings folder
   (`%APPDATA%\CutOptimizer\cutlist-template-<id>.dxf`), so the original may be moved or changed later (load it again to
   use the change).
4. *Built-in* goes back to the built-in sheet.

## Rules

- **Units and position:** millimetres, 1:1, the lower-left corner of the sheet at 0,0 (a drawing elsewhere is moved there).
- **Paper size:** the smallest ISO A size (A4–A0, landscape or portrait) around everything drawn; anything else is used as
  drawn (e.g. `500×350`). With an own sheet the paper size in the laser export dialog is not used.
- **Frame:** long horizontal and vertical lines (at least half the paper) are the frame; the parts stay 5 mm inside it.
  Frame lines, lines with a lineweight of 0.35 mm or more and lines on a layer named `FRAME`, `BORDER`, `OKVIR`, `RAHMEN`,
  `CADRE`, `MARCO` or `BOLD` are drawn with the thick pen, all others thin.
- **Entities:** lines, arcs, circles, polylines (LWPOLYLINE), ellipses, splines, TEXT, MTEXT and blocks (INSERT, also with
  attributes). Hatches, dimensions and images are ignored.
- **Fields:** a text containing `{Name}` gets the value; unknown names become empty. The SOLIDWORKS forms
  `$PRP:"Name"` and `$PRPSHEET:"Name"` work too, so a converted SOLIDWORKS sheet format keeps its fields. Names ignore case,
  spaces, `-`, `_` and `.`.

| Field | Value |
| --- | --- |
| `{Company}`, `{Address}`, `{TaxId}` | the company preset in use |
| `{ProjectName}`, `{ProjectNumber}`, `{Customer}`, `{Author}`, `{Date}` | Project tab (`{Date}` in the date format of the report language) |
| `{Title}` | document title (*Cutting list - laser parts* in the report language) |
| `{Scale}`, `{Sheet}`, `{Sheets}`, `{Format}` | scale, sheet number, number of sheets, paper size |
| `{any project field}` | every project field by its label or key (*Settings → Project data*) |

  Also accepted: `{CompanyName}`, `{Name}`, `{Number}`, `{DrawingNumber}`, `{Client}`, `{DrawnBy}`, `{VAT}`,
  `{SheetCount}` and the SOLIDWORKS names `SW-Sheet Scale`, `SW-Current Sheet`, `SW-Total Sheets`, `SW-Sheet Format Size`.
- **Logo:** draw a rectangle on layer `LOGO`; the logo of the company preset is fitted into it (the rectangle itself is not
  drawn). Without a logo image the company name is written there.
- **Title block corner:** the area with the field texts and the logo, grown over the short lines and texts that touch it,
  up to the right and bottom frame, is kept free of parts. To set it exactly, put its lines (or a rectangle) on layer
  `TITLEBLOCK`.
- **Parts list:** grows upwards from the top of the title block corner, as wide as the corner (at least 120 mm). A rectangle
  on layer `PARTS_LIST` sets its left and right edge and its bottom.
- **Drawing area:** a rectangle on layer `DRAWING_AREA` limits where the parts may go (otherwise: inside the frame).

If the file cannot be read when exporting (moved, deleted, not a DXF), the built-in sheet is used and the export reports it.
