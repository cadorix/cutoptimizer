# CutOptimizer user manual (v2.23)

CutOptimizer is a 64-bit C# COM add-in for SOLIDWORKS 2023, 2024, 2025 and 2026 (developed and tested on 2026). It reads weldment cut lists, or the plain solid-body geometry of imported (for example STEP) models, from the active part or assembly, manages stock and purchased bar lengths, optimizes one-dimensional cutting, and exports PDF and Excel reports.

This distribution is generic and contains no preconfigured company, address, tax ID, author, logo, or project data.

## Installation

1. Close SOLIDWORKS.
2. Run `CutOptimizer-Setup-<version>.exe` and accept the administrator (UAC) prompt.
3. Accept the licence agreement and finish the wizard. The last page confirms that CutOptimizer was installed and registered with SOLIDWORKS (or shows an error if the registration failed).
4. Start SOLIDWORKS and open `Tools > Add-Ins` to verify that **CutOptimizer** is enabled.

The add-in opens in the SOLIDWORKS Task Pane and is also available from `Tools > CutOptimizer`.

**Requirements:** 64-bit Windows 10/11, SOLIDWORKS 2023, 2024, 2025 or 2026 (developed and tested on 2026; older versions are not supported), Microsoft .NET Framework 4.8 or newer (included in current Windows 10/11), administrator rights for the installation.
The setup refuses to run while SOLIDWORKS is open and checks the .NET Framework version.

**Silent installation (IT departments):**

```
CutOptimizer-Setup-<version>.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG="C:\Temp\cutoptimizer-setup.log"
```

Optional: `/DIR="D:\Apps\CutOptimizer"` to choose the folder. The exit code is 0 on success and 8 when the files were installed but the registration with SOLIDWORKS (RegAsm) failed; the log explains any failure (for example SOLIDWORKS still running, an old .NET Framework or the RegAsm exit code).

**Uninstall:** `Settings > Apps > CutOptimizer > Uninstall` (or `unins000.exe /VERYSILENT` in the installation folder). The add-in is unregistered from SOLIDWORKS. Your settings, stock and component decisions in `%APPDATA%\CutOptimizer` are kept; the interactive uninstaller asks whether to delete them (default: keep), the silent one never deletes them.

The setup includes the SOLIDWORKS 2026 interop libraries (`SolidWorks.Interop.*.dll`); they are installed next to the add-in DLL and also work with SOLIDWORKS 2023 to 2025, because API calls newer than the running SOLIDWORKS are not made (see *Version 2.4*).

## Clean user settings

All fields start empty on a clean installation. User settings are stored in:

`%APPDATA%\CutOptimizer\settings.xml`

Settings from earlier branded builds are not imported or deleted.

The settings window can store:

- company name, address, tax ID, author, and logo;
- up to 10 **company presets** (v2.6) and the own cutting list sheet of each company;
- default purchased bar length;
- automatic opening of exported reports;
- project number and project name property mappings;
- interface language;
- report language.

Both default to English (also the setup wizard); another language is only used after it is chosen. The interface language and report language are independent. Changing the interface language updates the Task Pane immediately after saving. The `Tools > CutOptimizer` menu labels update after SOLIDWORKS is restarted.

## Setup wizard (v2.1)

The first time SOLIDWORKS starts with CutOptimizer (no `%APPDATA%\CutOptimizer\settings.xml` yet), the task pane opens and a **setup wizard** guides you through the settings the rest of the add-in depends on. Each step has a short explanation; where a value is read from the **SOLIDWORKS file properties** (custom properties of the part or assembly), a blue box says so and names the property - with a model open, the wizard also shows the value found in the active model.

| Step | What is set | Where the values come from |
|---|---|---|
| 1 Welcome, languages and units | interface and report language (the wizard switches language at once), display units mm or inches | on the first start the units of the active model suggest mm or inches |
| 2 Company on the reports | company, address, tax ID, default author, logo | typed - never read from the model |
| 3 Project data | source of *Project number*, *Project name*, *Customer*: `<Manual>`, `<File name>` or a custom property | the chosen custom property of the loaded part / assembly (file property, then the active configuration) |
| 4 Profiles (1D) | profile cutting on/off, default purchased bar length, kerf | cut-list properties LENGTH, MATERIAL, Description, Angle1 / Angle2, QUANTITY |
| 5 Sheets (2D) | sheet nesting on/off, standard purchase sheet sizes, cutting method (free contour, rectangles, guillotine cuts - v2.7) | thickness and material from the cut list (Sheet Metal Thickness / Thickness, MATERIAL) or the part material |
| 6 Laser DXF | property with the drawing number (default *Drawing number*, or none) | that custom property of every part (configuration first, then the file) |
| 7 Purchased parts | nothing to set - explains the Toolbox detection | custom property *Description* (also *DESCRIPTION*, *Opis*) of the component |
| 8 Summary | where every value comes from | - |

- **Finish** saves the same settings as the *Settings* dialog and the *Project* tab (languages, company, project field sources, bar length, kerf, profile / sheet sections, sheet sizes, drawing-number property). Changed sheet sizes replace the old standard purchase rows on the *Stock* tab; sheets in stock and your own rows are kept.
- **Skip wizard** (or closing the window) changes nothing; the wizard does not open again by itself.
- **Run it again** at any time: *Settings → Setup wizard…* (closes the settings without saving) or **Setup wizard** on the *CutOptimizer* ribbon tab.
- Settings files of v2.0 and older count as already set up - the wizard does not open on its own after an update.

## Display units: millimetres or inches (v2.1)

CutOptimizer can show and accept lengths in **millimetres** (default) or **decimal inches**. Choose it on the first step of the setup wizard or in *Settings → Languages and units*. On the first start, a model in inches (IPS or ft-in) suggests inches; the saved choice always wins after that.

- **What follows the setting:** the Parts, Stock and Sheet stock grids (column headers get "(in)"), the *Project* tab (kerf, allowance, minimum remnant, sheet gap and margin), the *Settings* dialog and the wizard, the cutting result, the PDF / HTML specification and cutting lists, and the Excel export (numeric cells in inches, 3 decimals).
- **Typing:** a plain number is in the chosen unit; fractions, feet and an explicit unit are read as well - `39 3/8`, `39-3/8"`, `20'`, `3'-3 3/8"`, `1000 mm` - in both modes. Sheet sizes are typed the same way (`96x48`).
- **Stored in mm:** the settings, the project data and the optimisation stay in millimetres; switching the unit does not change any value (an unchanged 6000 mm stays exactly 6000 mm, not 5999.988).
- **Stays in mm:** the laser DXF, the DXF of the nested sheets and the laser PDF cutting list (mm 1:1 for the cutting machine).
- **Stock import:** a column whose header has no unit is in the chosen unit; `(mm)`, `(cm)`, `(m)`, `(in)` and `(ft)` in the header are recognised. The template follows the setting.
- **US sheets (v2.8):** in inches the standard purchase sheets are **96 x 48, 120 x 48 and 120 x 60 in** (4' x 8', 4' x 10', 5' x 10'), in mm 2000 x 1000, 2500 x 1250 and 3000 x 1500. When the unit is switched (wizard or *Settings*) and the sizes are still the standard ones of the old unit, they and their plain purchase rows on the Stock tab change with it; your own sizes and every other stock row stay. Either side may come first and feet are accepted (`4'x8'`). A plain `4x8` in inches is 4 x 8 **inches** - the wizard says so and shows how to write feet; the same for `2x1` in mm.
- **Sheet thickness and gauges (v2.8):** in inches a thickness is shown to 4 decimals, as gauge tables give it (16 ga = `0.0598`, not `0.06`). In the sheet stock a **US gauge** can be typed as the thickness - `16 ga`, `16ga`, `#16`, `gauge 16` - and becomes the nominal thickness for the material of the row: steel (Manufacturers' Standard Gauge, 16 ga = 0.0598"), galvanized (0.0635"), stainless (0.0625"), aluminium (0.0508"); enter the material first. The material name decides: stainless / inox / 304 / 316 / 1.4301 …, galvanized / DX51D / Z275 …, aluminium / AlMg3 / 5052 / 6061 …, anything else is steel. A sheet in stock and a plate of the model belong together when their thicknesses differ by at most 0.02 mm, so `0.06` typed for a 16 ga part still matches.

## Report languages

PDF and Excel reports can be generated in:

- English;
- German;
- French;
- Italian;
- Spanish;
- Croatian;
- Polish, Czech, Portuguese, Turkish, Russian, Chinese Simplified, Chinese Traditional, Japanese and Korean (since v2.6, from the translation files `lang/pl.txt`, `cs.txt`, `pt.txt`, `tr.txt`, `ru.txt`, `zh.txt`, `zh-tw.txt`, `ja.txt` and `ko.txt`).

The selected report language applies to report titles, metadata, table headings, stock sources, profile types, sheet names, and page footers.

Further languages can be added as translation files (`lang/<code>.txt`, or `%APPDATA%\CutOptimizer\lang\` to try a translation without a build); a text a file does not translate is shown in English. Text that the standard PDF font cannot show (Polish, Czech, Turkish, Cyrillic, Greek …) is written in an embedded, selectable subset of Arial. See [translations.md](translations.md).

### Project data fields

**Settings → Project data** holds a field editor. Each field has: *On report*, *Page header*, *Label*, *Key*, *Source*, *Default* and *Width*. Built-in fields are Project number, Project name, Customer, Date, Author and Assembly count; you can add your own (work order, drawing set, ...).

- **Source** decides where the value comes from: *Manual*, *File name*, *Today*, *Default author*, or any SOLIDWORKS custom property name.
- Values you type are remembered **per model** in `%APPDATA%\CutOptimizer\projectinfo.xml`. A box with a yellow background differs from its source value; right-click it and choose **Reset to source value**. The add-in never writes SOLIDWORKS properties.
- *On report* puts the field in the project data grid of the PDF/Excel report; *Page header* prints it (up to three fields) in the header line of every page.
- **Order:** the fields appear on the Project tab, in the PDF and in Excel in the order of the list. Change it with ▲ / ▼ in the editor, or directly on the Project tab: right-click a field (box or label) → **Move up** / **Move down**. **Edit fields…** below the fields opens *Settings → Project data*.

#### Layout on the report (v2.1)

At the top of **Settings → Project data → Project fields** is the interactive layout: the project data cells exactly as the PDF prints them, drawn by the same code that draws the PDF, with the company, logo, report language and density currently chosen in the dialog and the values of the loaded model (otherwise *Sample text*). The field list (name, source, property) is below it, and both stay in sync - selecting a field in one selects it in the other. **Enlarge…** opens the same designer in a large window with the whole report header (logo, company, title, page header line):

- **Move** a field: drag it to another place in its row, into another row, or between / above / below the rows (a new row). A row takes up to 6 fields.
- **Width:** drag the line between two fields; the fields of a row share the full width in the ratio of their widths (1–6, also in the bar under the layout).
- **Hide / show:** drag a field to the grey area below the page to take it off the report, and drag it back (or double-click it) to show it again.
- **Right-click** a field: width, *Also in the header of every page* (up to 3 fields, marked *header* in the picture), *Move to its own row*, *Remove from the report*; **Automatic layout** returns to rows of six in list order.
- The bar under the layout shows the selected field: width, *page header*, remove / add.
- Keyboard: *Delete* removes the selected field, *Insert* adds it back, *+* / *−* change its width.

Changes go straight into the field list (the list order follows the order of the cells); in the large window they are applied with **OK**. **Save settings** stores them. Older settings, and **Automatic layout**, keep the previous behaviour: the fields flow in rows of six. Excel keeps the list order.

### Importing project data from ERP or other systems (v2.10)

If your PDM/ERP already writes the project data into SOLIDWORKS custom properties, map the fields to those properties (no files needed). For data that lives outside the model:

1. **Project tab → Template…** saves an Excel (or CSV) table with one column per project field, named as on the Project tab, and the current values in the first row. Fill it in with one project per row, or give it to whoever sets up the ERP export.
2. **Project tab → Import from file…** (Excel .xlsx, CSV/TXT, XML or JSON) shows a preview first: each column of the file, its value, the field it goes to (change it in the list or choose *(not imported)*) and the value now on the Project tab. With several projects in the file the row is found by *Project number* (*Settings → Project data → Match table rows by field*); **Choose row…** picks another one. Columns without a field are listed under the table.
3. **Import** fills the ticked fields. Imported values are remembered per model like typed ones; right-click a field → **Clear imported values** removes them.

A column is found by the field's key, its name, its *Column names for import* (*Settings → Project data*) or the built-in name in any language. A field chosen by hand can be remembered for that column name with the check box in the preview. The author is never imported (it is the name typed on the Project tab, for all models).

*Settings → Project data → Read a project file next to the model on every load* (off by default) reads `<model>.projectinfo.*` or `projectinfo.*` next to the model, or up to two folders above, on every load, for an ERP that writes one file per project. AI agents use the MCP tool `import_project_info`. File formats and matching rules: [projectinfo-import.md](projectinfo-import.md).

### Report density

**Settings → Report density** chooses *Compact* (default) or *Standard* (the layout of v1.17 and earlier). Compact uses a smaller page header, tighter table rows and a project data grid in rows of six, which makes typical projects about 30 % shorter. Dates follow the report language.

### Report table columns

The tables of the material specification (*Profiles*, *Sheets*, *Purchased parts*) have a default column order; the *Sheets* table uses Pos. | Sheet size | Thickness | Material | Quantity | Utilisation | Source, so *Source* is last as in the *Profiles* table above it.

To change the order or hide columns: **Settings → Reports → Report table columns** (before v2.7: *Settings → Optimization*). Pick the table; it is shown as the report prints it (dark header, sample rows, the real column widths and alignment, in the report language). Drag a column left or right to move it, drag it into the grey area below the table to stop printing it, and drag it back (or double-click it) to print it again. Right-click a column for *Move left / right* and *Do not print*; keyboard: ← / → select, Ctrl+← / → move, Delete / Insert hide / show. When the mass is switched off in *Reports*, the mass column is shown in the grey area as *mass off*. *Reset to default* restores the default order of that table. The position column is always printed (it can be moved, not hidden). The visible columns always fill the page width, in both report densities. The same order is used in the Excel sheets with the same columns (*Purchase*, *Purchased parts* - the unit stays next to the quantity - and the sheet summary on the *Sheet nesting plan* sheet).

**Purchased parts in the PDF (v2.18):** the designation, the description and the note share the column *Name* - the designation, or the name of the part when no designation is typed, with the note in small grey letters below it. Columns without a value in any row are left out, and a manufacturer, supplier, kind, material or finish that is the same in every row is printed once under the table instead of in a column. Excel keeps all columns for filtering.

## Interface languages

The complete Task Pane and settings interface can be displayed in:

- English;
- German;
- French;
- Italian;
- Spanish;
- Croatian.

## Workflow

The task pane follows three steps, shown in a step bar under the header: **① Load → ② Check → ③ Export**. The steps are buttons (v2.22): *Load* loads the model, *Check* opens the list of what needs a look, *Export* opens the export menu.
The header shows the loaded model and its state (● loaded, ○ result outdated).

The **Project** tab is a column of cards:

| Card | When switched on |
|---|---|
| **Project** (always) | the project data fields (by default project number, name, customer, date, author, number of assemblies, plus any fields you define) and **Edit fields…**; piece detection under *Advanced*. After loading the card closes to one line, see below |
| **☑ Profile cutting (1D)** | kerf, allowance, cutting angles, parts in the stock section (3D), sub-assembly marks; rounding and minimum remnant under *Advanced*; tabs *Pieces* and *Stock* |
| **☑ Sheet nesting (2D)** | plate outlines in the PDF; gap and sheet edge under *Advanced*; tab *Plates* and the sheet section of *Stock* |

Rarely used options are folded under **▸ Advanced**; the open/closed state is remembered. Switched-off optimisations are skipped and their tabs are hidden. The *Stock* tab holds both profile bars and stock sheets. All switches and values are remembered.

Steps:
1. Open a weldment part or assembly, or an assembly/part imported from STEP.
2. Click **Load model** (task pane or the *CutOptimizer* ribbon tab). A progress bar shows the progress and Esc cancels. The result is calculated automatically.
3. Review the **Pieces** / **Plates** / **Components** / **Stock** tabs. After any change the result is marked outdated (○) and recalculated when you open **Result** or export. Invalid numbers are marked red.
   The **Result** tab shows the cutting plan drawn as in the PDF report (v2.2), compact enough for a task pane a quarter of the screen wide: one data line and the bar (pieces, marks, cut angles, remnant) for every bar pattern, one data line and the sheet to scale for every sheet layout. Pieces carry the sub-assembly colour and mark (A, B, …) as in the PDF; point at a piece or part for its details, including the sub-assembly name, and click it to select it in the assembly and the FeatureManager tree (Ctrl+click adds), as in the other tabs. **Graphic / Table** above it switches to the text table (remembered).
4. Click **Export ▾** and choose the production package, the PDF report, the Excel workbook, or a file for one of the recipients in the submenus.

**Project tab in one view (v2.22).** After loading, the project data closes to one line (number, name, customer, revision and your own fields) with the number of assemblies beside it. Click the line to open it; the choice is remembered. A yellow mark shows that a value differs from the model, the file or the settings, and the tooltip lists all fields. The card stays open when neither a project number nor a name is known. *Settings → Cutting* has the same three values as the *Profile cutting (1D)* card: kerf, allowance and smallest usable remnant.

**Tables that fit a narrow pane (v2.22).** *Pieces*, *Plates*, *Components* and *Stock* show the columns you check first (profile or part, label, dimensions, quantity, source) without scrolling on a 420 px pane; on a wider pane the label or part name takes the spare width. *Pieces* and *Plates* have a search box like *Components*: type a profile, label, material, ID or dimension (`40x40 S235`, `1200`, `300x200`) and only the matching rows stay in view, with "4 of 11" next to the box; Esc clears it. The search only hides rows: the plan, the exports and AI agents always use all of them, and a part you select in SOLIDWORKS clears the search if it was hidden. **Actions ▾** opens the same menu as a right click on the table: machining allowance and deleting rows on *Pieces*, grain direction and CSV export on *Plates*, and marking, selecting, remembered purchased parts and *Show all columns* on *Components*.

**Result at a glance and a list to check (v2.22).** The *Result* tab starts with the key figures: bars, usable remnants, sheets with utilisation, mass, and material cost when prices are switched on. Pieces or plates that found no place are shown in red. The number next to *② Check* tells you how many kinds of items are open, for example pieces longer than the longest bar, invalid numbers, unrecognised bodies, components to check or missing heat numbers. Click a line of the list to go to the rows concerned, or to open the details. The list uses only what the add-in already found while loading and optimising; an empty list means there is nothing to report, not that the plan has been verified.

**Export and Tools menus (v2.22).** *Export ▾* is grouped by who receives the file: the production package, the PDF report and the Excel workbook are at the top, followed by *Workshop*, *Laser and sheets*, *Saw, NC1 and tube laser*, *Outside workshop*, *Purchasing* and *Customer and documents*. Everything that is not an export is in **Tools ▾**: confirm cutting, manufacturability check, changes since the last export, numbering and properties, several models and saved plans, licence, questions and ideas. Without a trial or licence a submenu shows the lock, or "(partly free)" when it holds a free function.

**Keyboard shortcuts (v2.22)**, while the cursor is in the task pane: **F5** loads the model, **Ctrl+P** writes the PDF report, **Ctrl+E** opens the Export menu, **Ctrl+F** goes to the search box of the current tab.

When another document becomes active in SOLIDWORKS, a yellow bar offers to reload; nothing is loaded automatically.

### Getting started and the sample model (v2.12)

While no model is loaded, the task pane shows a **Getting started** card with four steps: *Open your model or the sample* → *Load the model* → *Optimize and check the result* → *Export the PDF*. Each step is a link to the action itself (loading, the *Result* tab, the PDF report), and a step done in this session gets a green check mark. No weldment at hand? **Open sample model** opens the sample assembly `CX-001_demo.step` that the setup program installs in the `samples` folder next to the add-in; it is imported with your STEP import options in a new SOLIDWORKS window, and CutOptimizer then offers to load it. When the file is missing, a message says so. **Don't show again** hides the card; *Settings → Show getting started again* (next to *Setup wizard…*) brings it back.

During the 7-day trial (v2.14) a short card above it follows the trial: on the first days it points to *Getting started* and the sample; from the third day it lists laser DXF, sheet nesting, material specification and the bend list, each opening that function; the day before the trial ends it says when the trial ends, with a link to cadorix.com and *Enter key*. The day comes from the trial licence on this computer; nothing is sent. **×** closes a card for good (`TrialCardsClosed` in `settings.xml`). The cards are never shown with a paid licence or in a developer build (there, `CUTOPTIMIZER_TRIAL_CARD=1`, `3` or `6` shows one for testing).

### SOLIDWORKS ribbon

The add-in adds a **CutOptimizer** tab (parts and assemblies) and a menu/toolbar with: Open panel, Load model, PDF, Excel, Laser DXF, Settings, Licence (v2.0) and Setup wizard (v2.1).

Identical cutting patterns are grouped automatically. Matching part instances in an assembly are analysed once per file and configuration, then their quantities are combined.

## Profile detection

The add-in reads `WeldmentProfilePath` from the related `Structural Member` feature and detects common profile types such as square, rectangular and round tubes, angle profiles, IPE, HEA, HEB, UPN, channels, flat bars, and solid bars. Custom properties and description-based detection are used as fallbacks.

When the cutting-angle option is disabled, cuts are treated as straight cuts: 90 degrees relative to the saw, or 0 degrees in SOLIDWORKS weldment cut-list terminology.

When **Include cutting angles** is enabled, `Angle1`, `Angle2`, `Angle Direction`, and `Angle Rotation` are kept separate in the piece list, cutting patterns, PDF, and Excel output. The optimizer orders pieces by compatible adjacent end angles, aligns their cutting planes, and may turn or axially rotate a piece to reduce angle changes. `Out of Plane` parts use the SOLIDWORKS `Angle Rotation` value; when an older model omits that value, the add-in uses 90 degrees as a fallback.

The PDF cutting plan states the kerf used for optimization and explains the A1 and A2 markings. Every angled part uses three fixed-size text rows: length, A1, and A2. For an out-of-plane part, a red circular arrow marks the rotation and the third row shows the exact value in red, for example `A2 47.33°, R36.5°`. The diagram draws the slope of both end cuts. Compatible adjacent ends share one drawn cut line and one kerf; incompatible ends are shown as two separate cuts and consume two kerfs. When true proportional scaling would make short pieces unreadable, the diagram uses almost the full available column width, a clearly marked schematic scale, and a break symbol in the compressed remaining stock. Numerical lengths, stock use, kerf, and waste calculations always retain their exact values.

PDF output quality can be selected in Settings as 150, 300, or 600 DPI. The default is 300 DPI with high-quality line rendering enabled. Pages are rendered directly at the selected resolution. Straight-cut plans use a compact layout with up to 21 rows per page, while angled plans retain taller three-line rows.

Cut-list values are read in the units of the part that owns the cut list (Document Properties > Units), so parts modelled in inches, feet-inches, fractions, cm or m are converted correctly. All results are still shown in millimetres. For inch parts, keep at least 3 decimal places in the part's units, because SOLIDWORKS rounds the cut-list values to the displayed precision.

Before production use, compare the output against several completed projects, especially the way your profiles define `LENGTH`, `Angle1`, `Angle2`, `Angle Direction`, `Angle Rotation`, `QUANTITY`, `DESCRIPTION`, and `MATERIAL`.

## Solid-body (bounding-box) detection

Models made on another system and opened from STEP, IGES or Parasolid have no weldment cut lists. For these the add-in analyses every visible solid body directly:

- **Oriented bounding box.** The box is aligned with the frame most of the body's planar faces and cylinder axes follow, so parts modelled in place at any angle are measured correctly. Among equally aligned frames the smallest box is used.
- **Length axis and section.** The longest box side is the length; the other two sides form the profile (`W x H`). When that gives no known section (v2.15), the other two axes are tried and the one with a recognised section is taken, so a 120 mm stub of RHS 160x80x4 is a 160x80x4 tube of 120 mm. Weldment members take the length and the profile from the cut list, which goes before the geometry. A hollow section never becomes a solid one.
- **Profile recognition.** Prismatic bodies (volume = section x length, allowing for mitred ends) are recognised as square/rectangular tubes with wall thickness, round tubes (`Ø D x t`), round, square and flat bars, angles (`L W x H x t`), channels and IPE, HEA, HEB, IPN, UPN and UPE beams by their nominal dimensions, and (v2.19) the American W, M, S, HP, C and MC sections of ASTM A6 (`W8x31`, `C6x8.2`).
- **Cutting angles.** Mitred end faces of prismatic pieces give `Angle1`, `Angle2`, `Angle Direction` (Same / Opposite / Out of Plane) and `Angle Rotation`, so the existing angle-aware optimisation works on imported models as well.
- **Machined pieces.** Beams, channels and angles with holes, notches or copes keep their profile name (v2.19): the outside size and the position of the web and the flanges have to match a section of the tables. Other notched, drilled or milled bodies are listed with their bounding-box section only (profile type *Other profile*) and straight cuts, which is the stock they are cut from.
- **Curved pieces.** Rolled or bent bodies (large coaxial cylindrical faces) get the developed length at the mean radius. The label starts with `[⌒ R… / …° / box …]` so they can be reviewed.
- **Plates.** Thin bodies whose two large parallel faces dominate the surface go to the new **Plates** tab (length x width x thickness, number of holes, quantity) instead of the bar optimisation. Narrow plates go there too (v2.15): *Project → Advanced → Narrow plates* chooses between *cut from a sheet* (default) and *cut from flat bar*, with the length / width ratio from which a plate is sawn from flat bar (3). The choice concerns plain rectangles that are no weldment members, up to 150 mm wide (`FlatBarMaxWidthMm` in `settings.xml`); trapezoids and polygons always go to the sheets, weldment flat bars always stay bars. Flat bars of imported STEP models have no weldment data, so they count as narrow plates as well.
- **Positions and names.** Every part file is its own position with its exact name, also when another part (or a mirrored copy) has the same dimensions. Quantities are the number of component instances (identical bodies inside one part are counted together). The prefix shared by all names (e.g. `PRT_A2AT0AA0D10_`) is left out in the cutting layouts and drawings and stated in the page note; the Pieces tab, Excel and the legend show the full names.

Piece detection modes:

- **Automatic**: weldment members from the cut lists, every other body by its geometry (v2.15; before that, geometry was used only when the cut lists gave nothing).
- **Weldment cut list only**: weldment members, plates and swept profiles that are in the cut list (v2.20); other bodies are listed as unclassified (v2.15).
- **Solid body geometry (bounding box)** - geometry for every part, even weldments.

**No body gets lost (v2.15).** After loading, the add-in compares the number of bodies in the model with *profile pieces + plates + purchased parts + excluded + unclassified*. Bodies that are neither a piece nor a plate (hidden, unreadable, too complex, no size) are listed as **unclassified** with the reason: in the status line, in the answer to AI agents and at the end of the material specification (PDF and Excel sheet *Not in the plan*). Purchased parts are not read for cutting, but all their solid bodies are counted, also those inside purchased sub-assemblies. The status shows a warning when the count does not add up. Pieces that an AI agent excluded with `set_pieces` are printed there as well, under *Excluded from the cutting plan*, with the reason if one was given.

The plates list can be exported to CSV and is added to the Excel report as an extra sheet. Lightweight components are resolved automatically before reading. Material is taken from the body or part when it is assigned; STEP files normally carry none, so fill in the **Material** column before optimising if needed. Until then the parts of an imported model are counted as steel (7850 kg/m³, v2.19), and the specification and the offer say so; the mass follows when a material with a known density is typed.

### Offer from a STEP file (v2.19)

For companies that receive a weldment as a STEP file and have to answer with an offer: open the file in SOLIDWORKS, *Load model*, *Optimize*, *Export → Customer and documents → Offer*.

- **Imported assemblies are read as made parts.** The SOLIDWORKS import marks every part of a STEP file like a catalogue model. When the open model itself is an import, these marks no longer count: only standard parts (DIN, ISO …) and parts whose name holds a manufacturer and an article number are purchased goods. The Components tab still has the last word. A catalogue part placed in your own assembly is purchased goods as before.
- **Detection.** An imported model has no weldment members, so with *Weldment cut list only* it is read as *Automatic*; the setting itself stays as it is.
- **Comparison with the STEP.** Every body is compared with the piece it was read as (section x length, less the mitres; outline x thickness for plates). The status line shows a quiet note such as *STEP: 312 of 386 pieces match, 40 with holes or cut-outs, 34 to check.* Pieces to check (section not recognised, bent or machined body listed as a plate, free curve, volume that does not fit) are listed in the status details and at the end of the material specification (PDF and Excel). It never asks and never stops the work.
- **Rolled and bent sheets.** Shells, cones, roof segments, rings and ribbed panels of constant thickness are laid flat: the plates list shows them as *Sheet metal part* with the size and thickness of the flat blank, and nesting, cutting plan and laser DXF use its true contour with the holes. The blank is measured half-way through the thickness; check it against your own rolling and bending allowances. Shells with beads running around them are allowed to stretch by up to 1.5 % at the beads. A shell or cone that is closed all round is opened along one straight seam, away from holes if possible. Blanks larger than every sheet format are named as such: add a larger format, or decide where the part is divided. In the offer the material is in the sheets and the work is an item of its own, *Rolling and bending of sheets*, in kg, with a price per kg from *Settings → Costs and time*.
- **Other shaped and machined parts.** A STEP file also holds flanged rings, dished ends, bent tubes, castings and machines that no bar and no flat sheet can give. They stay out of the cutting plan, so no bar of an impossible size is ordered, and are listed under *Unclassified bodies* with their size and real mass. In the offer they are an item of their own in kg, with a price per kg from *Settings → Costs and time*; hot-dip galvanizing counts them too. A machined plate that fills at least 40 % of its box stays on the sheets and is listed to be checked. A body larger than any sheet (a floor or a foundation drawn with the machine) is listed as well, but its mass is not counted.
- **Offer.** *Holes and cut-outs in profiles* is an item of its own, counted in pieces, with a price per piece from *Settings → Costs and time*; without a price it stays in the offer and is named in the note. Further notes name the imported model, the result of the comparison and the number of pieces without a material.

Loading, the piece list and the comparison are free; the offer needs the trial or a licence. The model is only read, never changed or saved.

## Machining allowance and placement in the stock section

- **Machining allowance on length [mm]** (Project tab) is added to every cut length before optimisation, for example +5 mm for later machining. The value is remembered. The PDF and Excel cutting plans state the allowance used.
- **Machining allowance per piece** (v2.21): right click on one or more rows of the **Pieces** tab → *Machining allowance…* (0 to 200 mm). It replaces the general allowance for that row: 0 = exactly as in the model, empty = the general value. The cutting plan shows *705 (model 700)*. The saw list, the labels and NC1 have the cut length (in NC1 the whole extra is at end 2); the workshop drawing and the mass stay as in the model. The value is kept for the model.
- **Place pieces in the stock section (best orientation, several pieces per cut)** is meant for block or bar stock that pieces are machined from. Enter the stock on the **Stock** tab with its section as the profile, for example `87x91.5`, length `1000`, quantity `11`. For every piece the add-in tries all three axes of its envelope (the **Envelope L x W x H** column, filled automatically for geometry pieces and editable) as the cutting direction and both rotations in the section, and counts how many pieces fit side by side across the section including the kerf. It chooses the orientation that uses the least bar length for the required quantity. A sawn slice that yields several pieces is shown as `136.8 ÷2` - the slice is split lengthwise into two pieces.
- Typing a profile such as `87x91,5` or `87 x 91.5` on the **Stock** tab is recognised as the two dimensions of a solid stock section (decimal comma or point). `87x91,5x1000` also fills in the length 1000. The row gets the note *Solid section 87 × 91,5 mm* and placement in the stock section is switched on automatically. A small third value such as `40x40x2` is read as a wall thickness, so tubes and other hollow or open profiles are never used as solid sections.
- Stock rows with an explicit quantity are preferred; rows with quantity 0 (unlimited, such as the defaults added per profile) are used only when a piece fits no counted stock.
- Mitred pieces keep their length axis and one piece per cut. Curved pieces use their smallest envelope instead of the developed length.
- The Excel cutting-plan sheet lists the chosen placement of every piece (cut length, pieces per cut, position in the section, number of cuts).
- The PDF gets extra **Placement in the stock (top view)** pages: every cutting pattern is drawn as a top view of the bar (bar length × larger section side, true scale where readable). Each piece is drawn with its real outline (projection of the solid body, holes and notches included) inside its sawn block, coloured and labelled by its item number, the saw kerfs in dark grey and waste hatched. `×n` marks pieces stacked in the hidden section direction. A legend at the end shows the stock section of every piece type with the real section outlines in their arrangement, envelope, cut length, pieces per cut and number of cuts.

## Cutting optimisation

For straight cuts the add-in now optimises all bars of a profile together (branch-and-bound bin completion, time limited to a few seconds):

1. lowest material cost - the fewest bars; bars from stock and remnants count as cheaper than purchased bars, so they are used first;
2. waste concentrated in as few and as long remnants as possible (bars that are not needed stay whole in stock);
3. the fewest different cutting layouts.

When the minimum number of bars is proven (equal to the theoretical lower bound) the search stops after a short additional search for a better remnant distribution. Anything the search cannot place is handled by the previous greedy method. With **Include cutting angles** the previous angle-aware method is used unchanged.

- **Round cut lengths up to whole mm** (Project tab, on by default): every cut length including the allowance is rounded up, e.g. 435.7 + 5 = 440.7 → 441 mm.
- **Minimum usable remnant [mm]** (default 300): leftovers of at least this length are reported as usable remnants (status line, PDF bar label, Excel column); shorter leftovers are waste. The status line also reports the number of bars used and the stock bars that remain unused.

### Mitred ends (cut angles on)

Cut-list lengths are tip to tip. When two neighbouring ends are mitred, lean the same way and lie in the same plane, the next piece slides into the previous one:
- **Equal angles** share one saw cut, so the whole mitre (section × tan angle) is saved.
- **Different angles** save the smaller mitre. A wedge falls out between the two cuts.

The pieces are ordered and turned so that as many ends as possible share a cut, and otherwise nest as deeply as possible. After a greedy first order, a local search turns single pieces (end for end and around the axis) and reverses runs of pieces while the joints use less material. The cutting plan draws the nested lines, so only the real wedges show. When a bar has too many pieces for one row, identical neighbours are drawn as one segment (e.g. `6× 150`). The waste and remnant figures include this nesting. The section depth comes from the profile size (smaller side when unknown). Beams such as IPE/HEA are not nested.

**Point ends (v2.2).** An end made of two oblique planes that meet in a tip - e.g. a diagonal brace that fits into the corner of a frame - is a *point*. SOLIDWORKS writes `-` into the cut-list angle of such an end; the add-in then reads both flank angles from the body. The cutting plan draws the tip and writes both angles (`A1 45°/45°`, upper flank first; `^45°/45°` in the text table and Excel; the tooltip says *point*). In the optimisation a mitre of the neighbouring piece can share one flank of the point: equal angles share the saw cut, and the mitre slides in over the part of the section that flank covers. Two tips facing each other are not nested. A point turned around the bar axis against the other end of the piece (e.g. across the 40 side of a `40x30` tube while the other end is mitred across the 30 side) is read as an *Out of Plane* piece with that rotation, like a twisted mitre: red arrow and `R90°` on the plan, each end with its own cut depth.

**Square and oblique cut at one end (v2.22).** An end cut square and then obliquely, e.g. a diagonal that stands square on a chord and is cut off along the diagonal next to it, is written with both angles: `0°/40°`, on the drawn plan the upper cut first. The small blue dimension gives the length of the first written cut across the section. On the bar such an end counts as a square end: the saw cuts it square, the oblique cut follows on the piece, so lengths, bars and waste are the same as before. It counts as a second cut only when both planes cut across the whole body. The square part may be narrow (a few millimetres left beside a 45° cut); the oblique part has to cover at least 5 % of the cut depth on cut-list members and 12 % on other bodies. Notches, slots, holes, steps, small chamfers and weld bevels on the thickness of a flat bar are not read as a cut. The saw list (CSV), NC1 files and the tube laser list have one angle per end: they give the square cut, so check these pieces against the cutting plan.

**Cut depth (v2.2).** On a section with two different sides (e.g. `40x30x2`) a mitre runs across either the 30 or the 40 side. The add-in reads that side from the body and uses it for the nesting; pieces mitred across different sides never share a cut or nest. The cutting plan says it under the bar (*mitres across 30 mm*), or per end in brackets (`A1 45° [40]`) when one bar mixes both. Since v2.3 the same holds for standard beams whose height and flange width differ (IPE, HEA, HEB 300 and larger …): an `IPE 200` mitred across the web says *mitres across 200 mm*, across the flanges *100 mm*.

**Hidden lines of beams (v2.3).** On IPE, IPN, HEA, HEB and HEM (and UPN / UPE seen from the side) the pieces of the cutting plan and the graphic Result tab show the hidden edges of the section as thin dashed lines along the piece, so the fitter sees how to turn the beam on the saw: a cut across the web (side view) gives two lines just inside the top and bottom edge (the flanges), a cut across the flanges (top view) two lines around the middle (the hidden web), a section turned in between its projection. Straight pieces are drawn from the side. The orientation is read from the body (angle between the cut and the web); without it, it follows from the cut depth when height and width differ, otherwise an oblique piece gets no lines. Flange and web thickness come from the EN 10365 tables; the bar height is schematic, so the lines are kept a few pixels apart. A note in the legend explains the dashed lines.

## Bent (rolled) profiles (v2.5)

A weldment profile or a solid body bent on an arc - e.g. a square tube on a curved path - is recognised as a *bent piece* (cut-list and geometry mode):

- **Developed length** = volume / section area (theorem of Pappus): the length at the centroid of the section, also for sections that are not symmetric (an angle on an arc). The cut-list `LENGTH` of a bent member is replaced by it. The radius at the centroid, the inner radius, the angle and the side across which the profile is bent (*bend across 40*) are read from the body.
- **Profile name**: a bent tube gets the same name as the straight tube (`40x40x3`, *Square tube*), so bent and straight pieces of the same profile share the stock. Solid sections: *Square bar* / *Flat bar*; other sections `WxH`.
- **Rolling allowance**: the rolling machine cannot bend the ends, so a straight length stays at each end. *Rolling allowance per end [mm]* (Project tab, 1D advanced) - 0 = automatic, 1.5 × the side of the section in the plane of the bend (40 → 60 mm).
- **Two ways to roll** (*Bent profiles: roll the whole bar*):
  - off (default): every arc is rolled on its own; the cut length is developed length + 2 × allowance, the ends are cut off after rolling. The blank is sawn square (no angle on the cutting plan, no mitre shared with a neighbour); a mitre is cut after rolling together with the straight ends, and the bending list says so in the allowance column (*2 × 60, then mitre 35° / 0°*, v2.10);
  - on: the whole bar is rolled to the radius and the arcs are cut from it; only the two ends of the bar are lost. A rolled bar holds only arcs with the same profile, material, radius and bending side; straight pieces never go on it.
  - **Only where it saves material** (under *roll the whole bar*, on by default, v2.10): a rolled bar that would hold so few arcs that rolling them one by one takes less material is not rolled; its arcs are rolled on their own (also arcs longer than a rolled bar). The bending list then says e.g. *whole bar, 2 × 60; 1 pcs rolled on their own*.
- **Mitred ends** (drawn on the pieces of a rolled bar; an arc rolled on its own gets them in the bending list): the angle comes from the cut list, the side that is longer at each end (outer or inner edge of the arc) from the body. On the cutting plan the dashed arc bulges towards the outside of the bend, a straight dashed line shows the wall or leg thickness right inside the edge it lies on (e.g. the leg of an angle lying on the outside of the bend, both walls of a tube - like the hidden lines of beams), and the mitres lean as in the model; a piece on a rolled bar is never turned upside down.
- **Cutting plan**: a dashed blue arc on the bent piece, `R2480/45°` (inner radius) after its length, hatched rolling allowances (on the piece, or at the ends of a rolled bar), and under a rolled bar *roll the whole bar to inner R 2480 mm, bending across 40 mm; cut off the straight ends 2 × 60 mm*. Rolled bars give no usable remnant.
- **Radius**: the cutting plan, the bar note and the bending list give the **inner radius** (`R1000/65°`), which the rolling shop checks with its template; the bending list also gives the outer radius (for a template outside when the radius is too small), Excel also the radius at the centroid.
- **Bending list** (PDF page after the cutting plan and Excel sheet *Bending list*): for the rolling shop - piece, profile, bend across, inner and outer radius, angle, developed length, allowance, chord and rise on the inner edge (to check after rolling), quantity and a small sketch.

## Number of assemblies

**Number of assemblies** on the Project tab multiplies the quantities of one modelled assembly, e.g. one shelf drawn and five built. The Pieces and Plates tabs keep the quantities of one assembly; optimisation, PDF, Excel and the plates CSV use the totals. The PDF header and cutting-plan note and the Excel Project sheet state the number of assemblies, and the Excel Pieces sheet lists both the quantity per assembly and the total. The value returns to 1 when a different model is loaded.

## Components and purchased parts

The **Components** tab lists every component of the loaded assembly (file and configuration, quantity per assembly, sub-assemblies included):

- **Category** - *Manufactured* or *Purchased*. Toolbox parts are recognised automatically and set to *Purchased*; any other part, for example a model downloaded from a supplier, can be set by hand. Select several rows (Ctrl / Shift, or **Select purchased** / **Select fasteners**) and use **Mark as purchased** / **Mark as manufactured** for bulk changes.
- **Kind** - taken from the Toolbox category folder of the part (bolts and screws, nuts, washers, pins, keys, retaining rings, bearings, O-rings, seals, power transmission, structural members, jig bushings, rivets, studs, standoffs, PEM fasteners …; every category folder found in the Toolbox library is offered in the list, unknown ones under their folder name). Parts that are not from the Toolbox (own or downloaded models) get *Other* when marked as purchased. **Designation** (e.g. `ISO 4017 M10x30`, `DIN 125 A 8.4`, `DIN 471 25x1.2`, taken from the Toolbox configuration), **Strength class** (4.6 … 12.9, nut classes, washer hardness, A2-70 … A4-80, or a general material when no class is known: steel, stainless steel, aluminium, brass, bronze, copper, cast iron, plastic, rubber, other) and **Material / finish** (zinc plated, hot-dip galvanised, black, A2, A4, brass, aluminium, polyamide). Designation, class and finish are guessed from the file name, configuration and description; everything can be changed per row or in bulk. Only designations changed by hand are remembered, so automatic ones improve with newer versions.
- **Bearings** from the Toolbox get the designation from the configuration (`SKF - 61901 - …` → `SKF 61901`) and the description from the part type plus the size measured on the model, bore × outside diameter × width (`Radial ball bearing 12×24×6`). A designation typed by hand that is part of the automatic one (`61901`) is replaced by it.
- **Note** - free text per component, e.g. `Supplier - Elesa+Ganter`; can be applied to several selected rows at once and is printed in the purchased-parts list.
- **Article no., Manufacturer, Material** (v2.11) - filled in automatically for models downloaded from supplier catalogues. Native downloads carry the data in their file properties (CADENAS / PARTcommunity: `SUPPLIER`, `CATALOG`, `ARTICLENO`, `CNSORDERNO`, `MATERIAL`, `SURFACETREATME`, `NT`; TraceParts: `SUPPLIER`, `REFERENCE`, `DESIGN`); your own properties *Manufacturer* and *Article number* are read as well. Such models are set to *Purchased* by themselves and get the catalogue product name as description when they have none. STEP imports keep only a name, so there the manufacturer is taken from catalogue codes in the name (`GN 615.3-M8-K` → Elesa+Ganter, `BN 1409 …` → Bossard, `K0123.…` → KIPP, Fabory order numbers) or from a brand name (`skf_…`). Nothing is guessed: what is not found stays empty. The material falls back to the material assigned to the part in SOLIDWORKS (not for Toolbox parts). All three cells are free text - a value you type is shown in blue and remembered for that file; empty the cell to go back to the value of the model, type `-` for none.
- **Your own manufacturer rules:** the text file `%APPDATA%\CutOptimizer\manufacturers.txt`, one rule per line as `Manufacturer = regular expression` (searched in the file name and description of purchased parts, upper / lower case ignored, `#` starts a comment). The first bracket of the expression becomes the article number, e.g. `ACME = \b(AC-\d+)\b`. Your rules are tried before the built-in ones.
- **Remembered across projects (v2.11):** what you set for a purchased part (category, kind, designation, class, finish, note, manufacturer, article number, material) is remembered by *what the part is*, not by where its file lies: by manufacturer + article number for catalogue parts, by file name for parts recognised as purchased by their name (`DIN 7337 4,8x8`). The same part copied into the folder of another project is therefore recognised again. Toolbox parts and your own parts (many projects have an `Osovina.SLDPRT`) stay tied to their file, as before; decisions made in older versions keep working.
- **Shared between computers (company licence):** when *shared stock* is on, these decisions are also written to `CutOptimizer-purchased.xml` in the shared stock folder, so a part corrected on one computer is correct on all of them. Per part the newest change wins; without the folder (offline) the local copy is used and the next change is sent when the folder is back.
- **Add item (v2.11)** - purchased goods that are not in the model (glue, paint, cable, packaging): **Add item** makes a new green row; type its name in the *Part* column and fill in the other columns like for any purchased part. The quantity is per assembly and may carry a unit and decimals: `5 kg`, `2,5 l`, `12 m` (without a unit it is pieces). The **Add item ▾** menu also offers the items you typed for other models, the most used first - one click adds a copy. The rows are saved for that model (`%APPDATA%\CutOptimizer\manualitems.xml`), come back every time the model is loaded and are printed in the purchased-parts list, the Excel report and the supplier order. Right-click → **Delete added item** removes them.
- **Several rows at once:** besides kind, class, finish and note, the bulk field (second row of the toolbar) now also sets the *Designation*, *Manufacturer* and *Material* of all selected rows. Two rows with the same designation, class, finish, note, manufacturer, article number and material are printed as one line with the quantities added up - give them the same designation to merge them, a different one (or a different note) to keep them apart. An empty text goes back to the value of the model.
- **Where a value comes from:** hover over a cell of *Article no.*, *Manufacturer* or *Material* - the tooltip names the source. Normal colour = read from a file property of the model (or the material of the part), **orange = recognised in the name, please check**, **blue = typed in by hand** (also a designation you changed).
- **To check (v2.11):** the box *To check (n)* shows only the purchased parts whose catalogue data should be looked at - manufacturer or article number missing (standard fasteners and Toolbox parts are left out), values recognised only in the name (orange), and rows that contradict each other (red cell: one article number with two manufacturers or materials, one designation with two article numbers). Right-click → **Mark as checked** confirms the recognised values: the row is no longer orange and stays off the list in every project (**Back to "to check"** undoes it). Type `-` when a part has no manufacturer or article number on purpose.
- **Supplier and price:** two more columns, remembered per part like the manufacturer. The supplier order (*Export → Purchasing → Supplier order*) gets **one sheet per supplier**, goods without a supplier stay on the *Purchased goods* sheet. The price is the purchase price per unit in the currency of the cost settings; the offer gets a line *Purchased goods* with the sum of the priced items, and its note counts only the items without a price. In the material specification the columns *Supplier*, *Price* and *Amount* (price × quantity) are off by default: tick them in *Settings → Reports → Report table columns → Purchased goods*. With the amount shown, the table ends with the row *Total without VAT* (and how many items have no price). The Excel specification gets the same columns.
- **Mass of purchased parts:** when the model is loaded, every part marked as purchased is weighed: the volume of its bodies (in the configuration the assembly uses) × the density of its SOLIDWORKS material, or of the material named in the catalogue properties or typed in. Toolbox and catalogue models usually have no material: standard fasteners, bearings and other Toolbox parts are then counted as steel (7850 kg/m³; stainless, brass, aluminium or polyamide by the *Finish*) and the value is shown grey with the tooltip *Estimated*. A purchased sub-assembly (a bearing made of several parts) is the sum of its parts. Motors, seals, belts and parts of the kind *Other* without a material stay empty, because their models are not solid metal - type the mass from the data sheet. The column *Mass [kg]* of the Components tab shows the mass of one piece; type a value to set it (remembered for the part like the manufacturer), delete it to go back to the model. Hand-typed items with a quantity in `kg`, `g` or `t` are their own mass. The material specification (PDF and Excel) gets the column *Mass [kg]* with the mass of the row and the line *Mass of the purchased goods* under the table (`≥` when a row has no mass); both follow *Show mass on report* and disappear when no item has a mass. A part you mark as purchased by hand is weighed at the next load.
- **Net mass with purchased goods:** the card *Total with purchased goods* on the PDF specification (v2.18; a line in Excel) is the net mass of the parts of the cutting plan (profiles and sheets) plus the purchased goods. It is what is known of the mass that leaves the workshop; parts that are neither cut from bars nor nested are not in it. A star marks a mass that is not complete, and a note under the table names the items without a mass.
- **Supplier addresses:** with the e-mail drafts ticked, the order dialog lists every sheet and supplier of the order with an *E-mail address* column. The address is remembered for the supplier (by name) and written into the draft as the recipient; several addresses are separated with `;`. An empty cell leaves the draft without a recipient.
- **Supplier order as e-mail drafts:** tick *Also write an e-mail draft for every sheet (.eml)* in the supplier-order dialog. Next to the workbook CutOptimizer writes one draft per sheet - profiles, sheets and every supplier of the purchased goods - with a request text in the report language, your company name as signature and a workbook holding only that sheet attached. Open the draft in your mail program (Outlook opens it ready to send), add the recipient and send. CutOptimizer sends nothing itself and stores no e-mail addresses.
- **Open in catalogue:** right-click → opens the default browser on the manufacturer's catalogue for the article number of the row: built in for SKF, Schaeffler / FAG / INA, Elesa+Ganter, KIPP, norelem, Fabory, Festo, igus and Bossard; NSK, HIWIN, Rexroth, Halder, Würth, Elesa, Chiaravalli, Haberkorn, Blickle, Tente, Bonfiglioli, Lenze, Hettich, Locinox, Timken, Optibelt and Benkotehna are only known by their web site, so here (not in the reports) the part is looked for with a web search, like any other manufacturer. Your own address for a manufacturer goes into the rules (`@ Manufacturer = https://…{0}`, or a fixed page without `{0}`) and comes before the built-in ones.
- **Web page of a part (v2.16):** the column *Web page* takes the address of exactly this part at its manufacturer or supplier; *Open in catalogue* and all links of the reports open it first. It is remembered for the part like the manufacturer. The column is hidden while it is empty (*Show all columns*). CutOptimizer itself fetches nothing from the web.
- **Links in the PDF:** in the *Purchased goods* table of the material specification the designation, the name and the article number of a row with a manufacturer or article number are hyperlinks (blue, underlined): a click in the PDF reader opens the web page typed for the part, else the page of the article at the manufacturer, else the web site of a known manufacturer. A report never links to a web search (v2.16): a row without a known address has no link. The address is written when the PDF is exported. The Excel specification and the supplier order carry the same links on the designation and the article number.
- **Fewer columns:** a column that is empty in every row (article number, manufacturer, strength class, finish, material, supplier, price) is hidden; the grey note next to *Show all columns* says how many. Tick *Show all columns* to type the first value.
- **Remembered parts** (*Actions ▾*, also with a right click): *Recognition rules…* edits `manufacturers.txt` in a dialog with a box *Try a file name* that shows at once what the rules recognise, and counts the lines that are no valid rule. *Export remembered parts to Excel…* writes everything CutOptimizer remembers about components (key, part, category, kind, designation, manufacturer, article number, material, supplier, price, checked, note) as one sheet; correct it in Excel and take it back with *Import from Excel…* - rows are matched by the `Key` column, only the columns present in the file are touched, a new key adds a record and a deleted row deletes nothing. Load the model again afterwards.
- Decisions are remembered per file and configuration in `%APPDATA%\CutOptimizer\components.xml` and reused in every later project.
- Purchased parts - and everything inside a purchased sub-assembly - are left out of the cutting optimisation; their pieces and plates are hidden. A part changed back to manufactured needs **Load active model** again.
- **Quantity per assembly** can be typed in for purchased *and* manufactured rows (bold blue = typed; tooltip shows the model count; empty cell or right-click → **Reset to model quantity** goes back). For a manufactured part the typed number replaces its count in the assembly, so its profiles and plates are scaled; for a manufactured sub-assembly everything inside it is scaled in proportion (sub-assembly modelled 2×, typed 3 → each part inside ×1.5, purchased parts inside too). A typed count of a part inside such a sub-assembly is its total and wins. Manufactured counts take effect on the next **Load active model** (the status line says so); they are remembered per model in `quantities.xml`.
- The PDF gets the page(s) *Material specification - purchased parts* (designation, kind, class, finish, quantity × number of assemblies, description) and the Excel report a *Purchased parts* sheet. From v2.11 the columns *Article no.*, *Manufacturer* and *Material* are printed too - each only when at least one item has a value, so a list of Toolbox fasteners looks as before; they can be moved or hidden in *Settings → Reports → Report table columns*. Excel and the supplier order always contain them.

### Prices and VAT on the specification (v2.15)

*Settings → Reports → Purchased goods → Show supplier, price and total with VAT* adds the columns *Supplier*, *Price / unit* and *Total* to the purchased goods in the PDF and Excel specification, and the row *Total without VAT* at the end of the table. Without the cost summary (v2.17) two more rows give the VAT and the total with VAT (rate in the same place, default 25 %). Items without a price are counted next to the first sum. Off by default; prices and suppliers are typed on the *Components* tab.

### Cost of the material on the report (v2.17)

The PDF and Excel specification can show what the material to be ordered costs. Everything is off by default: *Settings → Reports → Prices on the report*.

- **Profiles:** price per bar, price per kg and total, with the sum. On the *Stock* tab type either the price of a bar or the price per kg; the other one is worked out from the mass when the profile is in the loaded model.
- **Sheets:** price per sheet, price per kg and total, with the sum. The sheet stock has a price per kg or per sheet in every row. A price per kg in a row without a thickness applies to all thicknesses and sizes that have no price of their own. Without any price in the stock, the price per kg of the material from *Settings → Costs and time* is used.
- **Hot-dip galvanizing:** net mass of the made parts x price per kg, with the minimum order amount (*Settings → Costs and time*). Purchased goods and parts of stainless steel, aluminium or material already galvanized (recognised by the name of the material) are left out. Without a price the summary says *not included*, never 0.00.
- **Cost summary at the end:** profiles, sheets, purchased goods, galvanizing, total without VAT, VAT and total with VAT. Bars and sheets from stock are marked *in stock* and are not added. When something has no price, the summary names it and marks the sums as incomplete (`≥`).
- **Note:** a highlighted text next to the summary says that the prices are approximate. The text can be changed in the settings (empty = default text in the language of the report), and the date and the source of the prices are printed when they are typed.
- **Workshop report without prices:** *Export → Workshop → Report for the workshop (PDF, no prices)* writes the usual PDF without a single price; *Workshop report: no prices at all* in the settings does the same for every PDF and Excel export.
- Every row is rounded to cents and the sums add the rounded rows, so the PDF, Excel and the AI tool `get_result` show the same amounts. A price never changes the cutting layout.
- **Shared stock:** update all computers to 2.17. An older version does not know the new prices and removes them when it saves the shared stock.

## Sub-assembly marks on the cutting plan

When an assembly is loaded, every piece is assigned to the position of the assembly it belongs to. Every component at the first level of the tree that splits the pieces into at least two groups gets its own mark (A, B, C …): a sub-assembly, a welded part (several weldment bodies in one part file) or a single-body part. A single wrapping sub-assembly is skipped. The name shown is `<Drawing number> <File name>`, where the drawing number comes from the custom property **Drawing number** (configuration-specific first, then the file property; also recognised: DrawingNo, Drawing No, Broj nacrta, Zeichnungsnummer).

- **Project tab → "Mark sub-assemblies on the cutting plan"**: turns the marking on or off. Below it is a table of the sub-assemblies with their mark, name and number of instances. Marks and names can be edited, and giving two rows the same mark joins them into one pile.
- **Pieces tab → column "Sub-assy"**: the mark of each piece. Pieces of one part used in several sub-assemblies appear as separate rows.
- The optimisation still runs on all pieces together, so the material use is the same as without marks. Afterwards every cut piece is labelled with its sub-assembly.
- **Cutting plan**: a small coloured badge with the letter on each piece, plus one legend line under the notes (e.g. `A Frame ×4  B Door ×2  · no mark = main assembly`).
- **Sorting page** "Sorting by sub-assembly": for each sub-assembly, which positions belong on its pile, with the cut length, quantity and a tick box.
- **Excel**: a "Sub-assy" column on the Pieces sheet and a separate sheet with the sorting list.

### Nesting algorithm (14.11.2026)
- Every sheet is filled in 12 ways: 4 part orders (longest side, area, short side, perimeter) × 3 MaxRects rules (best short side, best area, bottom-left). The filling with the most material wins, and on a tie the more compact one, so a larger remnant stays in one piece.
- Formats are chosen sheet by sheet. Every new sheet takes the format with the best utilisation for the parts still waiting (the largest of them must be on it), and on a tie the smaller format. This plan is compared with the one-main-format plans, and the one with the least purchased area wins.
- The last sheet moves to a smaller format when all its parts fit.
- Parts are placed as their blank rectangle at 0° or 90° - or, with *Nest by true contour* (v1.20), by their real contour (see *Plate nesting*).

## Plates from weldments and extrudes

Plates do not have to be sheet-metal parts. A body counts as a plate when one dimension is small compared with the other two: thickness at most 0.25 × width, and most of the surface lies in the two large faces. Long narrow flat bars up to the flat-bar width limit stay profiles.

- **Weldment cut-list items without LENGTH** (extruded gussets, end plates, base plates in a weldment part): each body is measured and plate-like bodies go to the *Plates* list. This works in every detection mode.
- **Parts without any cut list** (a plain extruded part): in *Weldment cut list only* mode their bodies are measured too. Only plates are taken; profiles still come from cut lists.
- **Profiles modelled as a sweep in a weldment part** (v2.20), e.g. a handrail along a spline, are in the cut list without LENGTH. In *Weldment cut list only* mode their section and developed length are read from the geometry, when the section is a known one; the length along a free curve is marked with (≈).
- **Weldment flat bars wider than the flat-bar limit** (Settings, default 150 mm), e.g. 200 × 8: listed as plates (length × width × thickness) instead of bar pieces.
- **Very complex bodies** (more than 1500 faces, e.g. perforated panels): the plate test uses the body box.

Plate names (Plates tab, sheet nesting plan, Excel):
- Weldment / extrude plates: `<Drawing number> <File name> - <cut-list Description>`, e.g. `CX-88-5 Stup ograde - Papuča 120x120`. Without a description only `<Drawing number> <File name>` is used.
- Sheet-metal parts: `<Drawing number> <File name>`.
- The drawing number is read from the custom property *Drawing number*.

## Plate nesting (sheets)

Plates are nested on the sheets of the **Sheets** tab. They come from two sources:
- **sheet-metal parts**: the flat blank from the cut-list properties *Bounding Box Length / Width* and *Sheet Metal Thickness*. Cached values are used and nothing is rebuilt, so complex laser-cut parts load fast.
- **flat solid bodies** detected by the geometry analysis.

**Sheets** tab (shown when 2D sheet nesting is switched on; remembered between projects), one row per sheet size:
- **Thickness** and **Material** - empty means any thickness / any material.
- **Length**, **Width** of the sheet.
- **Source** - *Inventory* or *Purchase*, as on the bar **Stock** tab. A remnant (offcut) is simply a row in stock; rows that older versions stored as *Remnant* are read as *Inventory*.
- **Qty.** - sheets available. Inventory rows are used up to this number. A *Purchase* row is bought as needed: its quantity is always 0 and the cell is locked (grey); switching the row back to *Inventory* unlocks it, the quantity stays 0 until one is typed.
- **Refresh** (also on the bar stock section) puts back the basic rows that are missing - a purchase bar for every profile of the loaded model and the standard purchase sheet sizes - for example after rows were deleted. Existing rows and typed quantities are never changed.
- The default rows are the purchase sizes 2000×1000, 2500×1250 and 3000×1500 (taken over from the old size list of 1.14).

On the Project tab (2D card, remembered):
- **Gap**: space between parts, default 5 mm.
- **Edge**: margin at the sheet edge, default 10 mm.
- **Nest by true contour** (v1.20, on by default): plates are nested by their real flat contour with its holes instead of the bounding rectangle. L-shapes, triangles and trapezoids interlock, and small parts (washers, discs, gussets) go into the holes of rings and flanges. The contours are read from SOLIDWORKS once after *Load active model* (same reader as the laser DXF; the status line shows the progress, Esc cancels and the plates are then nested as rectangles). Plates whose contour cannot be read are nested as rectangles and counted in the status details.
- **Rotation step** (under *Advanced*): 90° (0/90/180/270, default), 45°, 15° or 5° (free). Smaller steps can place oblique shapes better but take longer and do not always give a better result. Parts with a rolling direction (grain) are only turned so that it stays along the sheet grain.

How it works:
- Plates are grouped by thickness and material.
- Parts are placed as their blank rectangle (MaxRects, 90° rotation allowed), largest first.
- With *Nest by true contour* every sheet is also filled by the true contours (left to right, turned by the rotation step) and the filling that holds more material wins, so the result is never worse than the rectangle nesting of the same sheet. The gap is kept between the real contours (in practice 0.5-1.5 mm more than set, because the contours are nested on a 1 mm grid; coarser on sheets larger than about 3000 × 1500).
- Sheets from inventory are filled first, **smaller ones first** (so offcuts are used up before a full sheet is started), each up to its quantity. A sheet on which no remaining part fits is skipped.
- The rest goes on purchase sheets: the cheapest combination of sizes is chosen (smallest purchased area, then fewest sheets), respecting limited purchase quantities. The last sheet is moved to a smaller size when its parts fit.
- Plates larger than every usable sheet, or left over when stock and limited purchases run out, are reported.

Output:
- **Material specification**: a *Sheets* table (thickness, source, material, size, quantity, utilisation) with purchase, inventory and remnant sheets; the sheets to purchase are marked green.
- **PDF**: one *Sheet nesting plan* drawing per sheet layout, to scale, with the parts list. With true-contour nesting every part is drawn turned and placed exactly as nested, with its holes and bend lines (dashed); the utilisation is the true part area (holes subtracted) divided by the sheet area.
- **Excel**: a sheet with all positions (X/Y, rotation).
- **Result tab**: the sheets `L1, L2 …` drawn as in the PDF (graphic view), or rows `L1, L2 …` in the text table.

Loading notes:
- A part with many empty sheet-metal cut-list folders (laser patterns) stops scanning after 15 empty folders in a row.
- Any part stops scanning after 10 s.
- The status line shows the progress and Esc cancels.
- Timings are written to `%APPDATA%\CutOptimizer\load_log.txt`.

### Cutting method: free contour, rectangles, guillotine cuts (v2.7)

**Cutting method** on the Project tab (2D card, remembered) says how the sheets are cut. A line below the list says which machines the method is for, and a sketch shows the chosen method and follows every option (it is an example, not the loaded parts). The options under *Advanced* are grouped - *Spacing*, *Placing the parts* or *Order of the cuts*, *Offcuts and report* - and only the rows of the chosen method are shown.

- **Free contour** (laser, plasma, waterjet) - the nesting by true contour described above (the former checkbox *Nest by true contour*, on).
- **Rectangles** (laser, plasma, waterjet) - every part takes its bounding rectangle (the former checkbox off).
- **Guillotine cuts** (panel saw, shear) - every cut runs straight through the whole piece from edge to edge. The sheet is cut into strips, the strips across into parts, and so on. Options under *Advanced*:
  - **Cut width** - material one cut takes away (saw blade, default 3 mm; shear 0). It replaces the gap.
  - **Edge trim** - strip cut off all four sheet edges first (default 0). It replaces the edge margin.
  - **Cutting stages** - *2* (strips, then cross cuts), *3* (the pieces of a strip may be cut once more, default) or *No limit*. A part smaller than its piece always gets one more trim cut. More stages are never worse: the plan is made for every allowed number of stages and the one with the least sheet wins (equal: fewer stages).
  - **First cuts** - *Automatic* (both directions are tried), *Along the sheet length* or *Across the sheet*.
  - **Longest cut** - blade length of the shear; no cut of the plan is longer, and a sheet that cannot be started with such a cut is not used. 0 = no limit.
  - Parts are turned by 90° only; the grain direction is respected as in the other methods.
- **Shared cuts for rectangular parts** (free contour and rectangles, off by default) - parts whose outer contour is a plain rectangle (holes inside are allowed) are placed touching each other, so neighbours are separated by one cut instead of two. The other parts keep the gap. The plan with shared cuts is used only when it needs no more sheet than the plan without them. Each such part is smaller by half the laser cut width per shared edge - check that this is acceptable for the part.
- **Smallest offcut** (default 200 mm) - what is left of a sheet and is at least this wide everywhere is an offcut. With saw cuts these are the rectangles the cuts leave. In the free methods (v2.8) it is **everything no part needs**: every part takes the rectangle of its place plus the gap, strips and gaps narrower than this value are scrap, and each connected piece of the rest is one offcut - a rectangle, an L or any other stepped shape, with islands where parts were cut out of its middle. The offcuts are drawn green with the size of their box on the **Result** tab; the PDF report does not show them (v2.8). 0 = no offcuts.

Output of the guillotine method:
- **PDF**: the cuts are drawn on every sheet as red lines with their **number in the order of cutting** (thicker = earlier stage; the edge trim dashed), the sheet info shows the number of cuts and their total length, and a **Cut list** follows the sheet pages: number, stage, direction, stop (size of the piece the cut takes off), position and length of every cut.
- **Excel / HTML**: the same cut list and the offcuts as rows.
- **DXF of the nested sheets**: option **Cut lines and offcuts** - the centre lines of the cuts on the layer `SAWCUT` (colour 6) with their numbers on the label layer, the offcuts on the layer `REMNANT` (colour 4). With shared cuts a shared edge is written once.

**Offcuts → stock** (Sheets tab): adds the usable offcuts of the last nesting to the sheet stock as *Inventory* rows (thickness, material, size, number, note "Offcut <model> L<n>"). Do this once the sheets are really cut - the next nesting uses the offcuts first. An offcut that is not a rectangle is added with its contour, exactly like an offcut read from a DXF (*Contour from DXF…*), so the next nesting places parts inside its real shape.

### Offcuts of any shape and defects on a sheet (v2.7)

A sheet in stock does not have to be a rectangle. On the **Stock** tab, sheets section:

- **Contour from DXF…** adds an offcut from a DXF drawing (mm, 1:1; several files at once). The largest closed contour is the edge of the offcut, closed contours directly inside it are holes (parts cut earlier), contours inside a hole (slugs) and open lines are left out; closed contours on the layer `DEFECT` are defects. The contour is **turned automatically** so that its long side is the length. Enter the thickness and the material of the row - they are filled in by themselves for offcut files this add-in wrote, and the thickness is also read from a file name such as `offcut 8mm.dxf`. The *Shape* column shows `DXF`, the area of the material and the number of defects; length and width follow the contour and are locked.
- **Shape and defects…** opens the selected stock sheet to scale: **Turn 90°** and **Mirror** (the sheet as it lies on the machine, or seen from the other side), and **defects** - drag a rectangle over a scratch, dent or rusty place and no part is placed there; right-click removes a defect. This works on a plain rectangular sheet too. *Rectangle only* drops the contour again.

The nesting places the parts **inside the real contour** and keeps the *edge margin* to every edge of it - outer edge, holes and defects - in the methods *Free contour* (true part contours) and *Rectangles* (blank rectangles). Offcuts are used before bought sheets, smallest area first. *Guillotine cuts* need a rectangular sheet, so sheets with a contour or a defect are not used in that method. In the reports such a sheet is drawn with its real contour (holes white, defects hatched red, the dashed box is the size shown), its format is marked `(DXF)`, and utilisation and mass refer to the real area.

**The rest of every sheet as a DXF**: the dialog of the *DXF of the nested sheets* has the option **Rest of every sheet as a DXF contour** (on by default). Beside the nested sheets it writes `<name>_<thickness>mm_<material>_sheet<n>_x<count>_offcut.dxf` for every layout: the edge of the sheet with one hole per placed part (its outer contour), the defects on the layer `DEFECT` and thickness, material and number of sheets as a note. After cutting, add it with **Contour from DXF…** and the next job is nested into what is left. Not written for guillotine layouts (their rectangular offcuts go to the stock with **Offcuts → stock**).

### Grain direction (rolling direction, v1.20)

Bent sheet-metal parts crack less when they are bent **across** the rolling direction of the sheet. Each plate therefore has a grain direction that the nesting can respect.

- **Automatic:** the grain runs perpendicular to the bend lines of the flat pattern (the same bend lines as in the laser DXF). When a part bends in two directions, the direction with the larger total bend length wins (equal lengths: the grain along the longer side of the part) and the part is marked with **!**. Parts without bend lines are free.
- **Grain direction column** (first column of the *Plates (parts)* tab, header *Grain direction* / *Smjer valjanja* on two lines): an arrow shows the direction in the flat part - thin with a small **A** = automatic, bold = chosen by hand, orange with **!** = automatic with bends in two directions, **—** = free, **…** = not computed yet (the bend lines are read with the first nesting or when the part is opened). The tooltip tells the mode and the angle.
- **Choosing by hand:** click the Grain cell. A preview of the flat part opens (contour, holes, bend lines dashed in orange). Point at an edge or a line - it lights up - and click it: the grain becomes parallel to it. The arrow across the part and the text below the title show the result (*Bends run across the grain ✓* / *⚠ A bend runs parallel to the grain*). Buttons: **Auto** (back to the computed direction), **Horizontal**, **Vertical**, **Free (no constraint)**. Mouse wheel zooms, double-click fits the part again. **OK** stores the choice and the nesting is recalculated.
- **Several plates at once:** select rows with Ctrl / Shift (whole rows) and right-click, or use the **Actions ▾** button above the table: *Grain direction: free (no constraint)*, *Grain direction: automatic* (removes the stored choice), and - with exactly one row selected - *Pick grain direction…* (the picker above). A right click on a row outside the selection selects that row first. The default stays automatic.
- **Part that does not fit in the grain direction:** when a plate with a grain direction fits none of the sheet formats / stock sheets / remnants of its thickness and material in the grain direction but would fit turned freely, the nesting places it freely so a cutting plan is still made. It is marked: an orange **⚠** triangle in its grain cell (tooltip *Grain direction ignored by the last nesting*), the note *grain direction ignored* under the part in the legend of the PDF sheet page, and *⚠ Grain ignored* in the status line (details name the plates). Plates that fit no sheet in any direction stay unplaced as before.
- Choices are remembered per model and part (body) in `%APPDATA%\CutOptimizer\grain.xml`; a model that was never saved keeps them until SOLIDWORKS is closed.
- **Settings → Cutting → Sheets - grain direction:** *Respect the grain direction when nesting* (on by default) and *Rolling direction of the sheets*: along the sheet length (default, usual stock sheets) or along the width.

## Free functions (no licence needed)

These work without a trial or a licence, in every licence state, with no internet and no watermark:

- **Load a model** and look at the pieces, plates and purchased parts in the task pane.
- **Export → Purchasing → Cut list and bars to order (free)…** opens a window with two tables and **Save Excel…**:
  - *Bars to order*: for every profile and material the number of pieces, the total length and the number of bars, that is total length divided by the bar length, rounded up. The bar length comes from a purchasable row of the stock table for that profile, otherwise from the default bar length in the settings. It is an estimate: saw kerf, offcuts and the order of the cuts are not counted, and a line is marked when a piece is longer than the bar. The optimised cutting plan gives the exact number.
  - *Parts check*: pieces and plates without a material, plates without a thickness, pieces without a length, and one name used for parts of different size or material.
  - The Excel file has the sheets *Cut list* (every profile piece with length, both cut angles, quantity per assembly and total), *Bars to order*, *Purchased goods* (designation, type, quality, finish, quantity; no suppliers and prices) and *Parts check*.
- **One DXF per part** from the laser DXF dialog (cut contour and bend lines), see *Laser DXF export*.

Cutting plans and sheet nesting exports, PDF reports, the Excel cutting plan, one DXF with all parts, engraving and QR codes, NC1 and tube STEP, traceability, the 3D preview, supplier orders and the offer, and the AI-agent tools need the 7-day trial or a licence. The trial no longer starts when a model is loaded: it starts with the first export that needs it, or with *Start the 7-day trial* on the card in the task pane. Without the internet the free functions keep working. Without a licence, *Update* opens the download page on cadorix.com.

## Laser DXF export (Plates tab)

**Export laser DXF** on the Plates tab writes every plate and sheet-metal part of the loaded model into one DXF for the laser, laid out the way a cutting list is drawn by hand:

- One group per sheet thickness (and per material, when a thickness comes in several materials), framed and titled `Sheet 2 mm`. Inside a group the parts stand in rows, each part once, the long side horizontal.
- Above every part a label: `<drawing number> <file name>`, `Mat: …`, `Sheet: … mm`, `… pcs`. The words follow the report language; quantities include the number of assemblies.
- The same mark `<drawing number> <file name>` is engraved on the part itself (what is engraved is set by the **engraving logic**, see below) in single-stroke capitals (layer `ENGRAVE`), always as close as possible to the **bottom-left corner** of the part as it lies in the DXF, clear of the outline, holes and bend lines. The text shrinks down to 4 mm (also turned vertical). **Small parts (v2.1):** when it still does not fit, it goes on two lines, then below 4 mm down to *Smallest engraving on small parts* (default 2 mm, one line then two lines); only when the whole mark does not fit even then, only the first field of the engraving logic is engraved (reported). When there is no room at all it is left out and reported.
- The proposed file name is `<project number> <project name> - laser parts.dxf`; the suffix follows the **report language**, like the words inside the DXF.
- **One DXF per part (v2.14):** tick *One DXF per part* in the dialog to get every part as its own clean DXF instead of one drawing with all parts: the part at 0,0, cut contour, bend lines and engraving on their layers, no label and no frame. You choose a folder instead of a file. The file name comes from the template *File name of a part*, by default `{title}_{thickness}mm_{material}_x{qty}`, e.g. `CX-2026-014-6_Ploca_3_3mm_S235JR_x12.dxf`. Fields: `{title}` (the name from the engraving logic, usually drawing number and file name), `{name}` (file name), `{drawing}` (drawing number), `{thickness}`, `{material}`, `{qty}` (total quantity of the loaded model, number of assemblies included). Spaces and characters a file name cannot have become `_`, empty fields are left out, equal names get `_2`, `_3`; the dialog shows the name of the first part. *One folder per thickness* puts the files into subfolders such as `3mm`, or `3mm_S235JR` and `3mm_AISI_304` when one thickness comes in several materials. Existing files are replaced after a confirmation. The PDF cutting list, when ticked, is saved in the same folder. AI agents: `export_laser_dxf` with `one_per_part: true`. **This export also works without a licence** (after the trial, or with no trial at all): the dialog is then limited to one DXF per part with the cut contour and the bend lines; one DXF with all parts, engraving, bent views, the PDF cutting list and the AI-agent tools need a trial or a licence.

**PDF cutting list (v2.0, on by default):** next to the DXF the export writes a PDF with the same name - the drawing of the cutting list, so the DXF itself stays clean for the laser (outlines, bend lines, engraving and labels only).
- The PDF places the parts on sheets of an ISO A format (A4-A0 landscape, chosen in the dialog, default A3) at a standard scale (1:1, 1:2, 1:5, 1:10, 1:20, 1:50 …, and the workshop scales between them: 1:15, 1:25, 1:30, 1:40 …). The automatic scale is readable first: the largest drawing at which every part fits a sheet, a smaller scale only while the largest part keeps at least 0,3 of the frame width and it saves sheets - more sheets rather than tiny views. On every sheet the views are spread a little and centred in the frame. The scale can also be typed in the dialog (e.g. 1:12, 1:17,5, 2:1). *Only the PDF cutting list (no DXF)* writes the PDF alone (for checking the drawing). It is a vector PDF: lines stay sharp at any print size, the texts are real text.
- **Automatic scale:** the smallest scale at which every part (with its label and bent view) fits a sheet, or the next one when that needs fewer sheets. More parts go on further pages. A fixed scale can be chosen; a part too large for it is drawn over the frame and reported.
- **Every page:** ISO 5457 frame (20 mm filing margin) with centring marks; a **title block** in the bottom-right corner with the logo (*Settings → Logo*, the same as in the PDF reports), company and address, project name, document type and customer, author, date, project number, scale and sheet `1/2 A3`; above it the **parts list** of the page: *Pos.*, drawing number, name, material, thickness, quantity. Project data come from the Project tab as in the PDF report, the words follow the report language.
- **Parts:** grouped by thickness (heading `Sheet 2 mm`), each with the label `<pos> - <drawing number> <name>` / `<material> · <thickness> · <qty>`, cut lines black, bend lines dashed (blue, the other direction magenta), engraving thin grey, the bent views with their dimensions and the bend angles.
- **Own sheet (v2.6):** instead of the built-in frame and title block the PDF can use your own drawing sheet - a DXF drawn in any CAD with texts such as `{ProjectName}` or `{Scale}` that are filled in (*Settings → Company & appearance → Cutting list sheet*). The paper size then comes from the DXF. Rules: [cutting-list-template.md](cutting-list-template.md).
- With the PDF the DXF labels carry the same position numbers (`1 - CX-97-6 Lim 3`), and the bent views and bend texts are drawn only in the PDF. Without the PDF the DXF is written as before (bent views in the DXF when *Bent view* is on, labels without numbers).

Where the outline comes from:
- **Flat bodies** (plates, flat sheet metal, parts shown in their flat pattern): the loops of the largest planar face are read directly - lines, arcs and circles exactly, other curves as splines. Nothing is opened or rebuilt.
- **Bent sheet metal**: flattened inside the part and read like a flat plate - through its flat-pattern configuration (`…SM-FLAT-PATTERN`, created by a drawing with a flat-pattern view) when it exists, otherwise by unsuppressing the Flat-Pattern feature for a moment. The original configuration is restored. No window is opened and no document is activated (doing that from inside SOLIDWORKS crashed it in 1.15 before this fix). SOLIDWORKS may mark such a part as modified - nothing has to be saved.
- When "merge faces" is off in the flat pattern, all faces in the plane of the sheet are joined and the edges between them are left out.
- **Bend lines** come from the Bend-Lines sketch of the flat pattern, so they are exported even when that sketch is hidden. They are meant to be engraved for the press brake.
- **Bent view (v2.0)**: with the PDF cutting list on, these go only to the PDF. Otherwise, to the right of every bent sheet-metal part an isometric view of the bent part is drawn (hidden edges left out) with its three overall dimensions, and under it `Bent: 1380 × 354,4 × 40 mm` and `Bends: 4× UP 90° R2, DOWN 74° R2`. Every bend line gets its direction, angle and inner radius (`UP 90° R2` / `DOWN 90° R2`), written outside the part with a leader and an arrow to the line - texts of lines across in a column at the left, of lines running up in rows under the part, spread apart where lines lie close together (up = towards the laser, as the flat pattern lies in the DXF; the words follow the report language). The view is the one of the 8 isometric directions that shows the most panel and flange faces, so that every bend is seen; long edges that stay hidden are drawn dashed in the PDF. The bent shape is read from the folded part before it is flattened; the box of the overall size follows the flanges (straight edges) of the part, also when it is modelled at an angle. Everything is on `LABELS` (not cut) - with the bent view a sheet-metal part needs no drawing for the press brake. On by default; *Bent view next to bent parts* in the export dialog. The bend texts need the bend lines to be on.
- **Tolerances (v2.0)**: set a tolerance on a dimension of a feature in the part (e.g. the angle and length of an edge flange, a hole diameter H7) and it goes to the PDF cutting list / bent view: the angle and radius tolerance of a flange next to its bends (`UP 90° ±1° R2`), a tolerance of an overall size at that dimension of the bent view (`1780 ±1`), all others listed under the view (`Tolerances:` `Edge-Flange1: 40 +0,2/-0,1`). Symmetric, bilateral, limit, min/max and fit tolerances; general and block tolerances are not on a single dimension and are left out. A flat part with toleranced dimensions gets the list next to it.
- **Bend side up**: a bent part is laid into the DXF with the side it is bent towards facing up (towards the laser), so the engraved bend lines end up on the punch side of the press brake. The direction of every bend is taken from the folded part (the inner radius of the bend relative to the fixed face of the flat pattern), not from the largest face. When a part bends both ways it is turned towards the majority of its bends, and the bend lines of the other direction go to the layer `BEND_LINE_DOWN` with their own colour (reported after the export). Flat plates keep the side of their largest face.

Layers and colours (the colour is also written on every entity, for laser software that sorts by colour rather than by layer):

| Layer | Content | Default colour |
| --- | --- | --- |
| `CUT_LINE` | outline and holes | 7 white |
| `BEND_LINE` | bend lines (engraved), bends towards the laser | 2 yellow |
| `BEND_LINE_DOWN` | bend lines of bends the other way (parts bent both ways) | 6 magenta |
| `ENGRAVE` | mark on the part | 2 yellow |
| `LABELS` | labels, group titles, frames, bent views and bend texts (not processed) | 4 cyan |

Options in the export dialog (remembered):
- **Engraving logic (v2.1)**: a row of drop-downs, `[Drawing number] [File name] (+)`, that sets what is engraved on the part, in that order, separated by spaces. Every field is a custom property found in the parts (the configuration-specific value first, then the file value) or *File name*, *Material* or *Thickness* (`1,5 mm`). **(+)** adds a field, **×** removes one (at least one field stays). All fields stay in one line; too many scroll sideways. Next to the row a **preview** shows the mark of the part selected in the list (otherwise the first ticked one) in the engraving font. Fields without a value are left out; when none has a value the file name is engraved. The same fields **without material and thickness** name the part in the label above it, in the PDF cutting list and in the warnings (material and thickness have their own lines there). The **first custom property** of the row is the drawing number: the *Drawing No.* column of the PDF parts list, the file names of the nested-sheets DXF and the setup wizard use it. Default `[Drawing number] [File name]` - the same texts as before; settings of older versions give exactly that.
- **More rows (v2.10)**: **+ Row** under the engraving logic adds a row (at most four rows), each with its own fields and (+); **×** on the last field of a row removes the row. *Free text…* is a field typed in the dialog, engraved as it is (e.g. `NAR-2026-114`). Rows without a value on a part are left out. All rows are engraved with one height, the first on top, 1.6 times the height apart, next to the bottom-left corner like the single mark; on a small part the whole block shrinks (first row on one line, then on two) down to *Smallest engraving on small parts*, and when the block still does not fit only the first row is engraved as before (warning *only the first row engraved*). The preview shows all rows. The QR code modes ignore the extra rows.
- Parts to export (tick list), label text height, gap between parts, row width, frames.
- Engraving on/off, its text height and the smallest engraving on small parts; bend lines on/off; bent view on/off; PDF cutting list on/off with its sheet format and scale.
- Splines and ellipses: **keep** (SPLINE / ELLIPSE), **convert to arcs and lines** (v2.10) or **convert to line segments**, both within the *conversion tolerance* (default 0.05 mm). *Arcs and lines* fits tangent arcs (biarcs) to the curve, with a line where the curve is straight: the laser cuts smooth curves without the small corners of segments, and the DXF has far fewer entities (in the test curves about a fifth of the segments at 0.005 mm and a third at 0.1 mm). Every point of the curve is within the tolerance of the arcs and the arcs within the tolerance of the curve, the contour stays closed, the arcs meet tangentially except at real corners of the curve, and the curve is split at its inflection points. A part seen from the other side (bend lines) gets mirrored arcs correctly. Splines that come only with fit points (no control points) stay segmented. The default stays *keep*; settings of older versions keep their choice.
- Colour of each operation (AutoCAD colours 1-7).

The file is an AutoCAD 2000 DXF in millimetres, 1:1. Open contours are reported after the export. Every step of the export is written to `%APPDATA%\CutOptimizer\laser_log.txt`.

## DXF of the nested sheets (v1.20)

Besides the laser DXF (every part once, in rows), the add-in can write the **result of the 2D sheet nesting** as DXF: every sheet layout with the true contours of its parts at their places on the sheet, ready to be opened in the laser software and cut as nested.

Where: **Export ▾ → Laser and sheets → DXF - nested sheets…** (right after *Laser DXF…*) or the button **DXF - nested sheets** on the **Plates** tab, next to *Export laser DXF*. The nesting must be on and the model loaded; without sheet layouts the status line says so and nothing is written.

Options (remembered):

- **One DXF per sheet layout** (default; choose a folder) or **one DXF with all sheets side by side** along X with a chosen **gap between sheets** (default 200 mm).
- **Sheet outline** - the sheet rectangle (sheet corner = DXF origin 0,0) on its own layer `SHEET`, colour 8. It is not a cutting contour.
- **Part labels** - drawing number and name on the label layer, but only for parts without an engraved mark: an engraved part gets no label (never both), and a part whose engraving does not fit (or when engraving is off) gets the label centred just above its top edge (just inside the top edge when it would leave the sheet). The title above the sheet (`L<position> ×<number of sheets>  <length> × <width> mm  <Sheet> <t> mm  <material>  (<source>)`) is always written.
- **Engraving**, **bend lines** and **splines and ellipses** (keep / arcs and lines / segments) start from the choices of the laser DXF dialog. Bend lines (and the choice of the side facing up) are read only when bend lines are on in the laser DXF dialog.
- **Grain direction arrows** (default off) - double arrows on the note layer `GRAIN`, colour 3: the rolling direction of the sheet below it and of every part that has one.
- **Cut lines and offcuts** (v2.7, default on; only when the nesting has them) - guillotine cut lines with their numbers on `SAWCUT` (colour 6) and usable offcuts on `REMNANT` (colour 4). Set both layers to *not processed* in the laser software.

File names: `<name>` is `<Drawing Number> <File name>` of the loaded model - the drawing number is the file property chosen in the laser DXF dialog (*Drawing number* by default; without it the project number), the file name is the model file without its extension (the number is not repeated when the file name already starts with it). One file with all sheets: `<name> - optimized sheets.dxf`; the suffix follows the **report language** (hr *složene table*, de *optimierte Bleche*, …). One DXF per layout: `<name>_<thickness>mm_<material>_sheet<position>_x<number of sheets>.dxf`, for example `CX-93_Ograda_2mm_S235JR_sheet1_x3.dxf` - thickness with a decimal point, spaces replaced by `_`.

The engraved mark of every part sits next to the corner that is **bottom-left on the sheet**, also for parts the nesting has turned (the mark is placed again for the turned part; the text turns with the part). Identical sheets are written once; the number of sheets is in the file name and in the title. Existing files with the same names are replaced after a confirmation.

Geometry: the same contour reader, entities, layers and colours as the laser DXF (`CUT_LINE` 7, `BEND_LINE` 2, `BEND_LINE_DOWN` 6, `ENGRAVE` 2, `LABELS` 4, plus `SHEET` 8 and `GRAIN` 3). Every part is only turned and moved (arcs, circles, ellipses and splines stay exact, never mirrored - the side bent towards stays up). The placement is the one of the nesting (`SheetPart` placement contract); with the rectangular nesting the contour is centred in its blank rectangle. Warnings after the export: a part without contour (only its place is drawn on the label layer, nothing is cut), a contour that goes beyond its place on the sheet, or a contour that differs from the one used for nesting.

**CypCut:** map the layers as for the laser DXF (`CUT_LINE` → cutting, `BEND_LINE` / `ENGRAVE` → marking, `LABELS` → not processed) and also set `SHEET` and `GRAIN` to *not processed*. With one DXF per layout the sheet corner is at 0,0, so the DXF can be placed on the sheet origin of the machine.

## Importing the stock from CSV / Excel (v1.19)

The bar stock (**Stock** tab) and the sheet stock (sheet section of the Stock / **Sheets** tab) have an **Import...** button next to *Add* and *Delete*. It reads a warehouse list from **.csv**, **.txt** or **.xlsx** (first sheet; old **.xls** files must be saved as .xlsx or .csv in Excel first).

1. Pick the file. Encoding (UTF-8, UTF-16, Windows-1250/1252), the delimiter (`;` `,` tab `|`), quoted fields and shared-string / numeric Excel cells are detected automatically.
2. The header row is the first of the first 10 rows with at least two recognised column names, so title lines above the table are skipped. Column names are matched without case, spaces and diacritics, in the six interface languages (see below). Every target field has a drop-down in the **Column mapping** box, so a wrongly detected or unnamed column can be assigned by hand.
3. The preview lists every row; rows that cannot be used (missing/invalid length, thickness, width, quantity, unknown source) are red with the reason and are skipped.
4. Choose **Add to existing stock** (default; identical rows are merged and their quantities summed) or **Replace existing stock**, then **Import**. The grids behave exactly as after manual editing (the optimisation result is invalidated, sheet stock is saved).

Columns (any order, extra columns are ignored):

| Field | Used for | Recognised names (examples) |
|---|---|---|
| Profile | bars | profile, profil, oznaka, dimenzija, dimension, bezeichnung |
| Type | bars | type, vrsta, tip, profile type, profiltyp |
| Material | both | material, materijal, werkstoff, kvaliteta, grade |
| Length | both | length, duljina, dužina, länge, l, "length mm", "Length (m)" |
| Width | sheets | width, širina, breite, b, w |
| Thickness | sheets | thickness, debljina, dicke, stärke, t, s, gauge (v2.8: whole numbers in a *Gauge* column and `16 ga` / `#16` anywhere are US gauges for the material of the row) |
| Format | sheets | format, dimenzija, size, e.g. `2000 x 1000` (optionally `x 3` = thickness); also `4' x 8'`, `48" x 96"`, `60 x 120 x 1/4`, `120 x 60 x 16 ga` |
| Quantity | both | quantity, količina, kol, kom, qty, pcs, menge, anzahl, stück |
| Source | both | source, izvor, quelle (values: skladište / inventory / stock / lager and ostatak / remnant / rest / off-cut = *Inventory*; nabava / purchase / kupnja = *Purchase*, imported with quantity 0; empty = *Inventory*) |
| Note | both | note, napomena, opis, description, bemerkung |

Numbers accept a decimal comma or dot and thousands separators (`6.000`, `6 000`, `1,234.5`); a unit suffix `mm`, `cm` or `m` is understood (`6 m` = 6000 mm) and so is a unit in the header (`Length (m)`). A missing quantity column means 1 per row. For bars, a length can also be written in the profile text: `40x40x3 L=6000`.

**Save template...** in the import dialog writes an example file (CSV with `;` and UTF-8 BOM, or XLSX) with the headers in the interface language and two example rows, for bars or sheets depending on where the import was started.

## Stock that follows the workshop (v2.8)

- **The bar stock is kept.** The rows of the **Stock** tab are saved in `settings.xml` after every change (typing, *Add*, *Delete*, *Import...*, *Refresh*) and are there again in the next project and the next SOLIDWORKS session, as the sheet stock already was. The plain purchase row that *Load model* adds for every profile of the model (default length, note *unlimited*, no cost) is not kept - it is made again for the next model. Settings of v2.7 and older start with an empty grid, as before.
- **Bar remnants → stock** (Stock tab): adds the usable remnants of the last cutting plan as *Inventory* rows - every leftover at least as long as the *minimum usable remnant*, less the saw cut that separates it, in whole mm, note *Remnant CX-01 P3* (model and position on the plan). Rolled bars give no remnant. The plan stays valid (the rows are added at the end) and the same plan does not add its remnants a second time.
- **Confirm cutting...** (Stock tab and *Tools ▾*): use it when the last plan has really been cut. One question shows what changes:
  - the bars and sheets the plan takes from the stock (*Inventory* rows) are taken off - a row that reaches 0 is removed; *Purchase* rows never change;
  - the usable bar remnants and the sheet offcuts of the plan are added as *Inventory* rows (the bar remnants only if *Bar remnants → stock* was not used for this plan).
  A bar of the plan is found by its row on the Stock tab (profile, material and length must still match); a stock sheet by thickness (within 0.02 mm), material and size in either direction, the same shape first. Confirming the same model a second time asks first (*already confirmed at 14:05*). Afterwards the result is outdated, because the stock has changed.

## Shared stock in a network folder (v2.10)

With a **company licence** (several computers) all computers can use **one stock**: bars and sheets, remnants and offcuts included. No server is needed, only a folder every computer can write to.

- **Switch it on:** *Settings (⚙) → Cutting → Shared stock → Shared stock folder*, e.g. `\\server\share\CutOptimizer` (*Browse…* picks it). The stock is kept there in `CutOptimizer-stock.xml` (the previous version as `CutOptimizer-stock.bak`). Empty = the stock of this computer only, as before. With a licence for one computer the box is shown but locked, with the reason; a folder that is set stays unused until the licence is a company licence again.
- **First use:** when the folder holds no stock yet, CutOptimizer offers to move the stock of this computer into it; when it already holds one (set up on another computer), it offers to add the rows of this computer that it does not have yet (identical rows are not doubled). The stock of this computer in `settings.xml` is not changed and comes back when the shared stock is switched off (you are asked whether to copy the shared stock into it).
- **Working together:** every change (typing, *Add*, *Delete*, *Import…*, *Bar remnants → stock*, *Offcuts → stock*, contours, AI agents) is written at once and **merged** with what the other computers changed in the meantime: quantities count as differences (two computers each taking 2 bars of a row of 10 leave 6), a field changed on one computer and another field on the other both stay, a row deleted here keeps what another computer added to it meanwhile. **Confirm cutting** takes the used bars and sheets off and adds the remnants in one locked step on the stock as the folder holds it at that moment; when another computer took some of the same bars in the meantime, you are told how many were missing.
- **Up to date:** the stock is read again before every optimisation and checked every 20 seconds in the background; when another computer changed it, the grids follow (*Shared stock reloaded*) and the result is marked outdated. The Stock tab shows the folder and the last change (*computer (user), date time*).
- **Network down:** the Stock tab shows *Shared stock … cannot be reached* and the last known copy (kept on this computer in `%APPDATA%\CutOptimizer\shared-stock-<code>.xml`) **read-only**: the optimisation and the exports still work, but the stock cannot be changed (a message says so; nothing is changed). A change made just when the connection went away is not lost: it stays in the grid and in that file, marked *Changes are waiting to be saved*, and is merged into the folder as soon as it can be reached again, also after a restart of SOLIDWORKS. The folder is checked in the background, so a server that does not answer never blocks SOLIDWORKS (at most 3 seconds for an action you start).
- **AI agents:** `get_stock`, `set_stock`, `get_sheet_stock`, `set_sheet_stock` and `add_sheet_formats` work on the shared stock in the same way; `get_status` (`stock_storage`) and `get_stock` (`storage`) say whether the shared stock is used, whether it can be reached and who changed it last.
- **Try it on one computer:** start two SOLIDWORKS sessions (or a second Windows user) with the same folder, for example `%TEMP%\CutOptimizer-shared` (in a developer build the option is always available).

## Labels with a QR code or barcode (v2.8)

**Export ▾ → Workshop → Labels (PDF)...** makes a label for every cut piece and every plate of the last plan, to stick on the part after cutting.

- **Format:** A4 label sheets 3 x 8 (70 x 37 mm), 3 x 7 (70 x 42.3 mm), 2 x 7 (105 x 42.3 mm), or a label printer roll 100 x 50, 60 x 40 or 57 x 32 mm (one label per PDF page of the label size; print at 100 %).
- **Code:** QR code (default), barcode Code 128 or none. The QR code holds project number, mark, profile, length in mm, material, bar of the plan and the counter, e.g. `CX-01 | A12 | RHS 40x40x3 | 1234.5 mm | S235JR | P1 | 1/4`; the barcode holds project number and mark (`CX-01-A12`, accents dropped; only the mark when it does not fit).
- **Content:** profiles (in the order of the cutting plan, bar by bar) and / or plates (sheet by sheet when they were nested, otherwise from the plate list). On the label: the mark (short part name, or the cut-list name / profile), profile and length, material and sub-assembly, the cut angles when *Include cutting angles* is on, project number with the bar (`P3`) or sheet (`L2`) of the plan, and the counter `3/8` of that piece. **One label per piece** can be switched off: then one label per position with the quantity (`×8`).
- **Text (v2.10):** every line has the same height, the mark in bold; a long mark is wrapped onto up to three lines instead of being shortened with "…", and the whole text gets smaller only when it does not fit the label.
- The labels are a vector PDF with real text (sharp at any size, the QR code and the bars stay crisp). Trial exports carry the *TRIAL* line on every label. The choices are remembered.

## Material price and cutting time (v2.8)

After every optimisation the status line also gives an estimate for the offer, for example *Material ≈ 314,33 € (to purchase 203,10 €) · cutting ≈ 39 min (saw 20 min, sheets 19 min) · labour 26,00 €*. The prices and times are set in **Settings (⚙) → Costs and time**:

- **Material prices:** currency, a default price per kg and a table *material → price per kg*. A row applies when its name is contained in the material name (`S235` matches `S235JR`; the longest matching name wins, case is ignored). A bar with a **Cost** in the Stock tab uses it as the price of one bar; other bars are priced as stock length x kg/m x price per kg, sheets as length x width x thickness x density x price per kg. *To purchase* counts only the bars and sheets of the source *Purchase*.
- **Saw (profiles):** seconds per cut (default 60), seconds per bar for loading (90) and the mitre factor (1.5): every piece needs one cut, a piece with mitred ends one cut per mitred end, each taking 1.5 times as long.
- **Bars cut at once (bundle)** (v2.22): a table *profile → bars per bundle*, for example `SQ 16` = 6. The profile is written as in the Stock tab (case and spaces are ignored); a profile without a row is cut bar by bar, as before. Only bars of the same profile and material with the same row of cuts share a bundle (lengths and angles less than 0.1 mm / 0.1° apart); a bar whose cuts are only the beginning of that row may lie in it too. A bundle that is not full takes as long as a full one, loading is still counted per bar. The offer names it at the item *Cutting*, for example *saw 1 h 38 min, in bundles: 6 × SQ 16*. Only the time changes, not the cutting plan.
- **Laser / plasma (sheets):** cutting speed in mm/min (2000), seconds per pierce (2) and per sheet for loading (300). The contour length and the pierces come from the true plate outline (outer contour and every hole); without an outline from the rectangle and 60 mm per hole. Guillotine sheets count one saw cut per straight cut.
- **Hourly rate:** with a rate the labour cost is added; 0 = only the time.
- **Show the price and the time in the PDF and Excel specification** (off by default - the estimate is for your offer, not for the workshop): a line under the total mass in the PDF and on the *Purchase* sheet in Excel, with a note that it is an estimate.
- Anything without a price or a mass turns the material total into a lower bound (`≥`). Welding, painting and assembly are not included.

## Files for the saw: CSV and DSTV NC1 (v2.8)

Two entries in **Export ▾ → Saw, NC1 and tube laser** write the last cutting plan for the saw:

- **Saw list (CSV)...** - every cut in the cutting order, bar by bar, one row per position: `Bar;Bars;Stock length;Profile;Profile type;Material;Source;Cut;Mark;Length;Angle 1;Angle 2;Angle direction;Rotation;Quantity;Rest;Group;Project`. Machine format, the same in every language: `;` separator, decimal point, lengths always in mm, UTF-8 with BOM. *Angle 1 / Angle 2* are the left and right end as the piece lies on the bar (a flipped piece has them swapped), *Quantity* is the number of these pieces on one bar, *Rest* the remnant of the bar. Most saw controls and their office software (or a small import mapping) read such a list.
- **DSTV NC1 files...** - one `.nc1` file per distinct piece in a chosen folder (`<mark>.nc1`, `<mark>_2.nc1` when the same mark has another length). Each file holds the DSTV header block: order (project number), drawing (project name), piece mark, steel grade, total quantity, profile, profile code (`I`, `U`, `L`, `M`, `RO`, `RU`, `B`, `T`, `SO`; from the profile type, or from the profile name when the type is not a known one, e.g. `L 80x80x8`, `RHS 100x60x4`, `CHS 60.3x3`, `UPN 160`, `FL 50x5`), length, section (height, flange width, flange and web thickness from the EN beam table or the profile name, e.g. `RHS 40x30x3`), kg/m and the start / end cut angles in the web or the flange. Since v2.10 the round holes of the piece follow in a `BO` block (one line per hole: view, x, y, diameter, depth `0` = through), read from the body in the open model when the files are written: x from the start of the piece (end 1, the start cut), views `v` front (web of I / U / T, vertical leg of an L, front wall of a tube, y from the bottom edge), `h` back wall of a tube (y from the top edge), `o` top (top flange or wall, y from the front edge) and `u` bottom (bottom flange or wall, horizontal leg of an L, y from the back edge). A hole through a whole tube gives one hole per wall. **Slots** (two half circles joined by straight edges) are written on the same line with their centre as x / y, their width as the diameter and, after the depth, `l` and the distance between the centres of the two end arcs along x and along y, then the angle `0` (e.g. `o  400.00  30.00  18.00  0.00l  40.00  0.00  0.00` = an 18 mm slot, 58 mm long, along the piece); only slots along or across the piece; an oblique slot is written as an `IK` cut-out (v2.10). **Cut-outs through a wall** (rectangular or any outline of straight edges, arcs, ellipses or splines, e.g. a rounded opening in the web) follow as one `IK` block each, before `BO`: one line per point (view, x, y, radius), clockwise in the view as DSTV asks for inner contours, the last point repeating the first; a circular arc is one line with its radius on the point where it starts, `+` when it turns counter-clockwise and `-` when clockwise (DSTV 7th and 8th edition; arcs over 170° are written in two parts), other curves (ellipses, splines) as short straight segments at most 0.02 mm off the curve. Oblique holes, slots and cut-outs, pockets that do not go through and holes in pipes are not written; the status line counts them. **Notched or coped pieces** (a flange cut back, a cope at the end of a beam, also with a rounded corner) get the **outer contour** of every view as an `AK` block, before `IK`: the outline of the web (with the flanges, so the full height) and of each flange or wall, written like the cut-outs, but counter-clockwise (DSTV outer contour), closed, arcs with their radius. Plain pieces, also with mitred or compound ends, get no `AK`: their ends are the cut angles of the header. Pipes and round bars have no outer contour. Point ends are not represented. The **piece mark** goes in an `SI` block before `EN`, for the marking unit of the line: on the front view, 10 mm letters (smaller on low sections), 100 mm from the start, else in the middle, else 100 mm before the end, always clear of holes, cut-outs, cut ends and copes; spaces in the mark become `-`. **Parts welded on** (stiffeners, gussets, end plates or beams that touch an outer face of the piece: other bodies of the same SOLIDWORKS part and, when an assembly is loaded, parts of other files placed against it: web faces, the back of a U web, outer faces of flanges, legs and tube walls) get their outline as a `KO` block each, so the scribe or punch of the line marks where they go (written like the cut-outs: view, x, y, radius; the round footprint of a pipe, a round bar or a rounded plate as arcs with their radius); the piece mark keeps clear of them. When the copies of a piece (its bodies, or its placements in the assembly) have different parts welded on, that piece gets no `KO` (counted in the status line). Toolbox parts (bolts through the holes) leave no footprint. Switch both off with *Export → Saw, NC1 and tube laser → Marking in NC1 files (SI, KO)* for machines without a marking unit. **Check the first piece of a series against the drawing on your machine**: the reference edges of the views were taken from the DSTV views, not tested on a machine.
- **NC1 preview (PDF)...** - draws chosen NC1 files (from CutOptimizer or another program) as a PDF, one A4 page per piece: the views (top, front, bottom, back) to scale with the bar or its outer contour (`AK`), cut-outs (`IK`), holes and slots (`BO`), marking lines (`KO`/`PU`, blue dashed) and the piece mark (`SI`) where the file puts them, and a list of every item with its coordinates. Check a file before it goes to the line; blocks the preview does not draw are named on the page. The production package adds it to its `NC1` folder; AI agents get it with `export_saw` and `preview: true`.
- The cut angles are written as their size; check the direction of the first mitre on your saw before cutting a series. Trial exports carry `TRIAL` in the project / order field.

### Tube laser: STEP files (v2.12)

**Export ▾ → Saw, NC1 and tube laser → Tube laser (STEP files)…** writes the pieces of the last plan for a tube laser
(for example Friendess TubesT / Laser Pipe Cut): one **STEP AP214** file per distinct piece (the same pieces and marks as the
NC1 files: `A1.step`, `A1_2.step`) with the holes, cut-outs and mitred ends of the model, and `tube_laser_list.csv` next to them
with mark, file, profile, material, length, cut angles and quantity. The tube laser software reads the 3D piece and makes the
cutting path itself. Every body is copied into a new part that SOLIDWORKS makes without a window, saved as STEP and closed; the
model is not changed and the STEP setting of SOLIDWORKS is put back afterwards. A piece whose body cannot be found in the open
model is listed with the reason. AI agents: `export_saw` with `format: "step"`.

### Workshop drawings of profiles (v2.14)

**Export ▾ → Workshop → Workshop drawings of profiles (PDF) → Make PDF…** writes one sheet per distinct
profile piece of the last plan (the same pieces and marks as the NC1 files), like the single-part drawings of steel
detailing software, drawn by CutOptimizer itself (no SOLIDWORKS drawing is made and the model is not changed):
- the views of the piece that have something on them (top `o`, front `v`, bottom `u`, back `h` of a tube, as in DSTV), one
  above the other with the start of the piece (end 1) on the left, the outer contour with copes, notches and mitred ends,
  holes with centre lines, slots, cut-outs and the outlines of the parts welded on (blue dashed);
- ordinate dimensions from end 1 above each view and from the bottom edge of the view on its left, hole callouts such as
  `4× Ø22` and `slot 18 × 58`, the cut angles at the ends and the overall length;
- the section of the profile with its sizes and the faces marked, notes (holes per face, cut-outs, cut angles), and a title
  block with position, name, profile, material, length, quantity, mass per piece and in total, sub-assembly, project, author,
  date, scale and sheet number; logo and company from the company preset, like the laser cutting list;
- a long piece with features only near its ends is drawn **shortened** (up to three breaks) at a larger scale; the
  dimensions keep their true values and a note on the sheet says so. Standard scales only (1:1, 1:2, 1:5, 1:10, 1:20 …).
- Sheet size A4, A3 (default) or A2 in the same submenu, remembered. Texts follow the report language; vector PDF with real
  text. Without geometry from the open model (pieces whose body is not found) a sheet with the outline and the section is
  written and counted in the status line. AI agents: `export_drawings`.
- The drawings are only written when you choose them (never by the production package or another export). To remove the
  item from the menu: *Settings → Reports → Workshop drawings → Show in the Export menu* (v2.14.1; AI agents can still write them).

## Manufacturability check and bend list (v2.13)

**Tools ▾ → Manufacturability check…** checks every plate and sheet-metal part of the loaded model before
it goes to the laser and the press brake, against the machines of your workshop (**Workshop machines…** in the same window):

- **Errors:** open contours (the laser cannot cut them), a bend longer than the press brake, a bend that needs more force than
  the press has.
- **Warnings:** holes or slots narrower than *smallest hole × thickness* (width across the narrowest direction, so a slot counts
  by its width), holes closer to the outer edge than *factor × thickness*, holes beside a bend closer than *factor × thickness +
  inner radius* (they are pulled out of shape; a cut-out across the bend line is taken as a relief and not reported), sheets
  thicker than the laser cuts (per steel / stainless / aluminium, from the material name or density), no die between 5 t and
  12 t in the die list, a flange too short for the die (about 0.7 × V outside).
- **Notes:** parts smaller than the slat spacing (leave micro-joints), bends both ways (the part is turned over), bend lines
  without angle and radius, a model radius far from the radius the die gives in air bending (the flat length may be off).

The list is sorted by level; selecting a row draws the flat part with red circles where the finding is. The limits are saved in
the settings (*Workshop machines*: thickest sheet per metal, hole rules, smallest part, press length and force, V openings of the
dies, tensile strength Rm per metal); press length 0 switches the press brake rules off.

**Bend list (PDF)…** (also in the check window and as an item of the production package) writes one block per bent part: the flat
part with its bend lines numbered in the suggested order and a table with direction (UP = towards the laser, the engraved side, as
the part lies in the laser DXF), angle, inner radius, length, the shorter outside flange, the V die (closest to 8 × thickness that
the flange can span) and the force in tonnes (air bending, F = 1.42 · Rm · t² · L / V). The order puts the bends with a free short
flange first, shortest first; it is a suggestion and is not checked for collisions with the tools. AI agents: `check_parts`
(findings and bend list, `bend_list_pdf: true` writes the PDF).

## Material traceability (EN 1090, v2.13)

For steel structures to EN 1090-2, pressure equipment (PED, EN 13445, AD 2000) and ASME vessels and piping every piece must be
traceable to the heat (cast) and the certificate of the material it was cut from.

- **Switch:** *Traceability (EN 1090)* in the Stock tab shows three more columns in the bar stock and the sheet stock: **Heat**
  (typed), **Certificate** (double-click chooses the PDF, with a file double-click opens it, Shift + double-click chooses
  another, Delete removes it; the grid shows the file name, the tooltip the full path) and **Type** of the certificate
  (EN 10204: 2.2, 3.1, 3.2, or `MTR` for a certified mill test report of ASME / ASTM material).
- **Rule** (next to the switch) says what the documents must show; it is checked when cutting is confirmed:

  | Rule | Heat | Certificate | Heat engraved by the laser |
  |---|---|---|---|
  | Record only | - | - | - |
  | EN 1090 (steel structures) | needed | 2.2 for S235 / S275, 3.1 for S355 and higher, stainless steel and aluminium | - |
  | PED / EN 13445 / AD 2000 | needed | 3.1 or 3.2 | expected (transfer of the marking) |
  | ASME VIII / B31.3 | needed | MTR, or 3.1 / 3.2 | expected (transfer of the marking, UG-77) |

  What is missing (pieces and plates without heat, without certificate, with a lower type, or a laser engraving without the
  heat field) is listed before the cutting is confirmed, and the cutting is only confirmed when you say so. The rule is written
  into the record, so a model gets its rule back when it is loaded (a workshop that builds structures and vessels does not have to
  switch by hand), and the PDF footer names the rules of the newest cutting. The rules follow the usual reading of the standards;
  check them against the version your customer or notified body works to.
- **Heat read from the certificate:** when a certificate PDF is chosen (in the stock or in the confirmation window), the add-in
  reads it with the text recognition of Windows (`CutOptimizerOcr.exe`, also for scanned certificates, about 1 to 2 seconds) and
  fills in the heat and the type (a mill test report without an EN 10204 type becomes `MTR`). It looks for the heat under or next to *Heat / Cast / Charge / Schmelze / Coulée / Colata*, skips
  dates, sizes, material numbers and chemical analysis, and joins variants of one heat that the recognition read differently
  (`2SSLOS05` → `25SL0505`). A certificate with several heats (several items) offers them for choice; a heat already typed is
  only replaced after asking. Always compare the result with the certificate: the status bar says what was read.
- **Heats of purchased material…** (button next to *Confirm cutting…*, shown with the switch on): the heat and certificate of the
  material the plan buys, entered after the calculation and before the cutting, one row per purchased bar length and per sheet
  size. The heats are then on the cutting plan, the labels and the laser engraving; the plan itself does not change. A PDF or a plan
  on the phone made before has to be exported again.
  - After a new calculation a heat stays with the same profile (or thickness), material and size. When the plan now needs more bars or
    sheets than the heat was entered for, it stays too, but the row is marked *entered for 3* and *To check* lists it: the additional
    material may be from another heat. Saving the window settles that. New material starts empty.
  - The heats are kept per model (`%APPDATA%\CutOptimizer\purchaseheats.xml`), also after SOLIDWORKS is closed, until the cutting is
    confirmed. A renamed or moved model starts without them.
  - All purchased bars of one row have one heat; a delivery of several heats cannot be split yet.
- **Confirm cutting** with the switch on asks, after the usual question, for the heat and certificate of the material the plan
  buys, filled in with what was entered before (it can still be changed); empty means unknown. Bars and
  sheets taken from Inventory rows bring their own heat. Bar remnants and sheet offcuts added to the stock keep the heat and
  certificate of the bar or sheet they come from, so a remnant used months later is still traced.
- **Record:** each confirmation adds an entry (date, Windows user, pieces and plates with mark, profile or thickness, material,
  length, quantity, heat, certificate, bar P / sheet L of the plan) to `<number>_<name>_traceability.xml` next to the model.
- **Export → Customer and documents → Material traceability (EN 1090)…** writes the record as PDF and Excel (same name) and copies the certificate PDFs
  into a `Certificates` folder beside them, ready to hand over with the documentation. Before any cutting is confirmed it shows the
  current plan as a preview (heats from the stock rows and those entered for purchased material).
- **Heat on the cutting plan:** with the switch on, the PDF and Excel cutting plan, the sheet plan and the plan on the phone show
  the heat of every bar and sheet. Bars of different heats are separate positions (`P1`, `P2` …) even when they are cut the same.
  An unknown heat is an empty box in the PDF, to be filled in by hand at the saw, and *unknown* on the phone. When a usable remnant
  goes back to the stock, the plan says *Before cutting, copy the heat onto the remnant too*, because the marking is often on the
  end that is cut off. A long heat gets a smaller font and then more lines; it is never shortened. A heat typed or changed later
  is on the plan after the next export. The package for an outside workshop has no heats, it cuts its own material.
- **Labels:** with the switch on, piece and plate labels carry the line *Heat …* (labels of different heats are not merged).
- **Heat engraved by the laser (transfer of the marking):** *Laser DXF → Engraving* has the field **Heat (traceability)**. With
  traceability on, a plate cut only from sheets of one heat gets that heat engraved next to its mark (also in the DXF of the nested
  sheets); a plate the plan cuts from sheets of several heats gets none and a warning, because which copy is which is not known.
  Put the field in the first row or in a further row of the engraving.
- AI agents: `heat` / `certificate` / `certificate_type` in `get_stock` / `set_stock` (and the sheet stock), `traceability` and
  `traceability_rule` in `get_settings` / `set_settings`, tools `export_traceability` and `read_certificate`
  (heats and type read from a certificate PDF; nothing is changed).

## Several models and saved cutting plans (v2.8)

**Tools ▾ → Several models and saved plans** collects the pieces and plates of several models into one cutting run and saves a cutting plan as a file:

- **Add this model to the run** - keeps the loaded model as it was optimised: its pieces, plates (with contours and grain), purchased parts and sub-assemblies, quantities already multiplied by its number of assemblies. Load the next model (a part or an assembly, also from another project) and add it too; adding the same file again replaces it.
- **Cut all models together (n)** - one optimisation over all models of the run with the options and the stock of the current task pane (Stock and Sheets tabs, kerf, remnants). Pieces without a sub-assembly get the model name as their group, so the cutting plan and the sorting list show where every piece belongs; a piece mark already used by an earlier model gets the model number in front (`2-P1`). The result stays until the next optimisation and all exports use it (PDF, Excel, labels, saw files, laser DXF of the nested sheets, *Confirm cutting*).
- **Clear the run** empties the list; the run is also forgotten when SOLIDWORKS is closed.
- **Save cutting plan...** writes the shown result with its project as a `.cutplan` file (XML): stock, pieces, plates and contours, bar patterns, sheet layouts with cuts and remnants, sorting list, project data. A run of several models is saved the same way.
- **Open cutting plan...** loads a `.cutplan` without the model: the result grid, the preview and every export work as after the optimisation, so a plan can be printed again or confirmed at the saw weeks later. The next **Optimize** (or **Load model**) works with the loaded model and its grids again. The laser DXF of single parts still needs the model, because it reads the geometry from SOLIDWORKS.

## Production package (v2.10)

**Export ▾ → Production package…** (first entry of the menu) writes every export the workshop needs in one go into one folder, by default next to the model: `<project number>_<project name>_<date>`.

- Choose the exports once: material specification and cutting lists (PDF), Excel report, laser DXF of the parts (with the cutting list PDF when that is on in the laser dialog), DXF of the nested sheets, labels (PDF), saw list (CSV), DSTV NC1 files (subfolder `NC1`) and the supplier order. The choice is remembered; exports the model has nothing for are greyed out.
- Every export uses the options last chosen in its own dialog (laser options, nested-sheet options, label format and code, order groups) and the file names the single exports offer. Nothing is asked per export.
- A folder that already holds files is confirmed once; files with the same names are replaced. The laser DXF is always written as a DXF (not *PDF only*), so the package never carries an old DXF.
- A failed export does not stop the others. At the end a summary lists every file written, what failed and the laser warnings; the folder opens when *View after saving* is on.

### Own or outside workshop (v2.21)

At the top of the package window you choose who gets it:

- **Own workshop**: every export as before.
- **Outside workshop**: for a workshop that buys and cuts its own material. It gets the *Cut list* as PDF and Excel instead of the cutting plan, the laser DXF of the parts, the bend list and, when ticked, NC1 files with the finished lengths of the model (without your machining allowance and rounding). Bars, nested sheets, labels, the saw list, the supplier order and the offer are not offered, and no prices are written.

*Separate DXF for each part* below *Laser DXF of the parts* writes one DXF per part instead of one file with all parts, with the file names and thickness folders of the laser DXF settings. It is off by default. With a revision every name ends with it (`4mm/CX-041-203_Bracket_4mm_x2_Rev1.dxf`), also for parts that did not change, so the laser shop always gets a complete set. When the file name of a part already starts with its drawing number, the number is written only once.

*Without bent parts*, offered for an outside workshop, writes the laser DXF of the flat parts only. It is for workshops that make their own flat patterns for their tooling: the bent and rolled parts stay in the cut list, and the message at the end names them. It is off by default and remembered.

The ticks are remembered separately for both, and the package for the outside workshop goes into its own folder (`…_cut_list`).

### Revisions (v2.21)

Type a **Revision** (`0`, `1`, `B` …) and, if you like, the reason for the change. The package is then an *issued revision* of the model:

- `Rev 1` is printed on the pages, in Excel and on the labels, and added to the file names (`CX-014_Frame_cutting_plan_Rev1.pdf`) and to the folder. Separate part DXF files of the package get it too. NC1 files, and part DXF files exported outside the package, keep their names, because they belong to a part and not to a revision (the DXF name template has the field `{rev}` for those who want it).
- From the second revision on the package also has `…_changes_Rev1.pdf`: the issued revisions with date, author and reason, and below them what changed since the one before.
- The window shows what changed since the last issued revision before you export. The next free revision is suggested; when nothing has changed, the same revision stays, for example for a second workshop. A revision that was already issued in another state can be replaced or continued with a new one.
- The history (the last 20 revisions) is kept on this computer and belongs to the path of the model file: a renamed or moved model starts a new history. Nothing is written into the model.
- When you replace a revision in its folder, older files that the new package did not write again (for example of a part that is gone) are named at the end. They are not deleted.

An empty field means a package without a revision, exactly as before.

## Supplier order (v2.10)

**Export ▾ → Purchasing → Supplier order (Excel)…** writes an order or request for quotation with only what has to be bought:

- **Profiles:** the bars of *Purchase* rows of the cutting plan (profile, type, material, bar length, number of bars, mass);
- **Sheets:** the sheets of *Purchase* rows (thickness, material, format, quantity, mass);
- **Purchased goods:** bolts, nuts, washers, bearings … of the model (designation, type, quality, finish, quantity, description).

Each chosen group is a sheet of its own, with the company and project block on top, empty *Unit price* / *Amount* / *Note* columns for the supplier and *Requested delivery date* / *Note* lines under the table. Stock, remnants, cutting plans and your own prices are not in the file. The groups are chosen per order (steel and fasteners usually go to different suppliers) and remembered; an order of purchased goods alone gets its own file name.

## Surface to paint and surface treatment (v2.10)

After every optimisation the status line, and with *Show mass on report* the PDF (card *Surface to treat*) and Excel specification, give the surface of the cut parts, e.g. *Surface to paint: 11,8 m² (profiles 10,8 m², sheets 1,0 m²)*.

- **Profiles:** outer perimeter of the section x length. Standard beams (IPE, IPN, HEA, HEB, HEM, UPN, UPE) 2h + 4b − tw x 2 from the EN 10365 sizes (about 3 % more than the tables, which subtract the root radii); round tubes and bars π x D; other sections 2 x (width + height) from the body or the profile name (`80 x 40 x 4`, `Ø48,3`). Hollow sections count only outside; end faces are ignored.
- **Plates:** both faces (true outline minus holes when it is known, else length x width) plus the edge (contour length x thickness).
- **Prices** (*Settings → Costs and time → Surface treatment*): painting per m² and hot-dip galvanizing per kg (net mass of the cut parts). With a price the estimate adds e.g. *painting 11,8 m² ≈ 94,15 € · galvanizing 350,4 kg ≈ 280,31 €*. 0 = not estimated.

## Changes since the last export (v2.10)

The most common workshop mistake is cutting from an old cutting list. Every export (PDF, Excel, laser DXF, nested sheets, labels, saw files, supplier order, production package) saves what was sent to the workshop; the next **Load model** of the same file compares the model with it.

- **Banner** under the toolbar: *Changes since the export of 11.12.2026 14:30: new 2, removed 1, changed 3* with **Show changes**. The table lists every change with its colour (new green, removed red, changed yellow), the position (part file, or profile and cut-list item, plate description, purchased designation) and what changed, e.g. *Length: 1500 mm → 1550 mm*, *Quantity: 4 → 6*, *Thickness: 3 mm → 4 mm*.
- **Compared:** profile positions (quantity, profile, material, length, cut angles), plates (quantity, material, thickness, size) and purchased parts (quantity, designation, description, strength class, finish). Lengths within 0.5 mm and angles within 0.15° count as unchanged; the order of the rows does not matter.
- **Pairing:** a position keeps its identity by its part file (and sub-assembly); cut-list items of a weldment by their cut-list item and profile; plates by their description. A renamed part file is shown as removed and new.
- **Reports:** with changes, the PDF gets a page *Changes since the last export* right after the material specification and Excel a sheet *Changes* (switch *Print the changes in the PDF and Excel* in the table window, on by default). Every export of the same revision lists the same changes; the next load compares with the newest export.
- **Switching it off while drafting** (v2.14): *Settings → Reports → Changes since the last export* has two switches, also at the bottom of the changes table: *Show the changes after loading* (the banner) and *Print the changes in the PDF and Excel*. With both off nothing about changes is shown or printed; every export still saves the reference, so switch them on again before the model goes to the workshop and the next load compares with the last export.
- **Accept as the new reference** stores the state now without exporting (for example when the workshop already knows about the change).
- Snapshots: `%APPDATA%\CutOptimizer\revisions\<hash of the model path>.xml`, one per model file (configurations of the same file share it). A model that was never exported has nothing to compare with. AI agents: `compare_revision`.

**More precise comparison (v2.21).** Besides sizes and quantities the comparison now finds a moved, added, removed or resized hole or cut-out, a changed outer contour, a mirrored plate, changed bends, and holes, notches and the direction of the mitres of profiles.

- The shapes are read when they are needed: for a package with a revision, with *Show changes* and for AI agents, not while a model is loading. On a large assembly this can take a while; Esc stops it.
- A shape that could not be compared is never called unchanged. The table, the PDF and Excel say *contour not checked* or *holes not checked* with the number of parts. This applies to rolled profiles, to round tubes with holes and to references saved by an older version. With profiles switched off it says *profiles not compared*.
- A hole moved after the model was loaded is noticed too: before each comparison the add-in checks whether the part has changed since its shape was read.
- *Tools ▾ → Changes since …* opens the comparison at any time, also when there is no yellow line.
- As soon as a model has an issued revision, the changes are listed against that revision. Exports for your own check do not move the reference any more.

## Cut list for an outside workshop (v2.21)

**Export ▾ → Outside workshop → PDF for an outside workshop…** and the same in Excel. Many workshops buy the material themselves and plan their own bars, so a cutting plan for your stock is of no use to them. This report lists the parts only:

- **Profiles** by section and material: mark, quantity, finished length, both cutting angles, a sketch of the cut directions, mass.
- **Plates** by thickness and material: size of the blank, holes, bends, mass; then the bending list of the rolled pieces, the purchased parts and the changes since the last revision.
- **Not in it:** bars, sheets, offcuts, kerf, machining allowance, prices, suppliers and the link to the cutting plan.

Lengths are the finished sizes of the model over the longest points; the note on the first page says so. It also says that the workshop plans the layout on bars and sheets and, when there are bent parts, that their flat patterns are made with the bend allowance of the model, which has to suit the tooling of the workshop. The report needs no stock and no optimisation. *Settings → Reports → Outside workshop* leaves out the purchased parts when you supply them yourself. AI agents get it with `export_report` and `audience: "outside"`.

## Offer with a weld estimate (v2.10)

**Export ▾ → Customer and documents → Offer (Excel)…** / **Offer (PDF)…** writes a calculation for the customer from the loaded model and the last cutting plan, with the company and project block as in the other reports:

| Item | Quantity | Unit price |
|---|---|---|
| Material, profiles | kg of the bars (bars when a mass is missing) | mean price from the material prices or the bar price |
| Material, sheets | kg of the sheets | price per kg |
| Cutting | hours of saw and laser (as in the cost estimate) | hourly rate |
| Welding | hours: arc time / arc time share + tacking per joint | welding rate |
| Fitting | parts x minutes per part | welding rate |
| Filler metal and gas | kg of wire | price per kg |
| Painting / galvanizing | m² / kg, only when priced | price per m² / kg |

Then subtotal, margin (%) and *Total excl. VAT*. In Excel the amounts, the subtotal, the margin and the total are formulas, so a quantity, a price or the margin can be changed in the file. Items without a price stay in the list with an empty unit price and are named in a note (the total is then shown with ≥); purchased goods are not priced and are mentioned in a note. A second sheet / page *Welds* lists the welds by position (joints, weld per end, a, length, weld metal). The margin is asked for every offer and remembered.

**Welds** come from one of three sources. Only one is used for a model and they are never added up; the offer, its page *Welds* and the cost line say which one:

- **Weld beads of the model** (fillet beads of weldments and cosmetic weld beads, also in the parts of an assembly), read only when the offer is exported, so loading stays fast. Length of a fillet bead = its volume / (leg² / 2); cosmetic beads take the total length of the weld folder; bead size = leg z, a = z / √2. The dialog lists the sources found in the model and lets you choose another one.
- **Joints of the profiles** (no weld record and no weld beads, an incomplete record, or *Welds from: joints of the profiles only*): every profile end is welded all around its section (the outer perimeter, as for painting). A mitred end makes the weld longer (perimeter x (1 + 1/cos angle) / 2) and counts as half a joint, because two mitres make one joint; a square end is a whole joint (T-joint on another member or on a plate). a = 0,7 x wall thickness rounded to 3, 4 or 5 mm, the wall from the profile name (`80x40x4`, `Ø48,3x3,2`, `L50x50x5`) or the beam table (thinner of web and flange); otherwise the *a when the wall is unknown*. Welds of plate to plate (gussets, ribs) are not counted.

Weld metal = a² x length x density x (1 + reinforcement), from a weld record its volume x density x (1 + reinforcement); arc time = weld metal / deposition rate; welding time = arc time / arc time share + tacking per joint; filler = weld metal / yield. Settings in *Settings → Costs and time → Welding and offer*: welding hourly rate (0 = the cutting rate), deposition rate (3,5 kg/h, MAG Ø1,2), arc time share (35 %), fitting and tacking per joint (3 min), filler price per kg, filler yield (90 %), reinforcement (15 %), share of welded profile ends (100 %), a when the wall is unknown (4 mm), fitting per part (0 min) and the margin. With *Show welds in the cost line* the status after the optimisation (and the cost line of the report) adds e.g. *welds ≈ 4,2 m a3, 1 h 37 min (estimated from the joints) ≈ 73,58 €*.

The production package can write the offer too (*Offer / calculation (Excel and PDF)*, off by default: prices are not for the workshop).

## Cutting plan on the phone (v2.10)

A QR code in the header of the PDF report opens the bar cutting plan on a phone in the workshop: one card per bar pattern with the profile, material, bar length and source (purchase or stock), the cuts in cutting order with big tick boxes, the cut angles and sub-assembly marks, the remnant to keep, and the progress at the top (*5 / 10 pcs · Bars 1/3 · 50 %*). Tick a cut when it is cut; when all cuts of a bar are ticked the bar counts as done and the rows are free for the next identical bar. A filter by profile and *Hide finished* keep long plans short. The sheets of the plan are listed as a summary.

- **Switch on:** *Settings → General → 3D preview for QR codes → QR code "cutting plan on the phone" on the PDF and Excel cutting plan* (off by default, because the plan is sent to a server). Then every PDF report (also in the production package and from AI agents) gets the code on the material page and on every cutting plan page, between the logo and the company block (about 11 mm with the compact layout, 17 mm with the standard one). The Excel report gets it on the *Cutting plan* sheet, right of the project data (about 37 mm), with the caption under it as a link to the plan; the production package publishes the plan once for its PDF and Excel.
- **Without the PDF:** *Export ▾ → Workshop → Cutting plan on the phone (QR)…* publishes the plan and shows the code on the screen, with *Copy link* and *Open in browser*.
- **Where it goes:** the same place as the 3D preview: the Cadorix cloud (kept 70 days after the last export, needs a subscription or trial) or a folder of your own web server (`p\<id>\index.html` and `plan.bin`). The plan is encrypted in the add-in and the key is only in the QR code (after `#`), so the server cannot read it.
- **Same code after a new export:** a new export of the same model replaces the plan behind the same address, so plans already printed show the new state. Ticks of bars that did not change are kept.
- **Ticks stay on the phone:** they are saved in that phone's browser only and never sent anywhere; two workers on two phones each see their own ticks. *Clear ticks* starts again. The last opened plan also opens without a signal.
- **When publishing fails** (no internet, server error, no licence token) the PDF is still written, without the QR code, and the add-in says why. It waits at most 20 seconds.
- Languages: the page follows the report language (English, German, French, Italian, Spanish, Croatian; decimal comma where the language uses it) and the units of the report (mm or inches).

## AI agents (MCP, v2.8)

An AI assistant (Claude Desktop, Claude Code, Cursor or any other MCP client) can use CutOptimizer: load the active model, read the cutting plan, exclude profiles, change the bar stock, add sheet formats, change the cutting settings and export the PDF / Excel reports and the laser DXF. *Settings → General → AI agents (MCP)* switches it on (off by default). The setup option *Connect CutOptimizer with Claude Desktop* does it in one step. The MCP server is `CutOptimizerMcp.exe` in the installation folder; set-up for each client, the tools and troubleshooting are in [docs/mcp.md](mcp.md).

- Models are never opened, changed or saved by the agent. Stock, sheet formats and settings are changed the same way as in the task pane; excluded pieces only until the next load.
- Local only: a named pipe that only the current Windows user can open, no network port. Every call is logged in `%APPDATA%\CutOptimizer\agent_log.txt`.
- Needs a licence or trial; trial exports carry the TRIAL watermark as usual.

## Licensing (v2.0)

CutOptimizer is a yearly or monthly subscription (the yearly one is cheaper): **Single** (1 computer) or **Company** (one key for 3 computers). Activation is online only.

- **Trial:** the first time you click **Load model** the add-in starts a free trial on this computer (once per computer; a few days with full function). Nothing is contacted when SOLIDWORKS starts. If the licence server asks for an e-mail address, a small dialog asks for it. Without internet the status line and the licence bar say so and offer **Retry**. Trial exports carry a **TRIAL** watermark: a large light-grey "TRIAL" across every PDF page plus "TRIAL - CutOptimizer" in the footer, a first row "TRIAL - CutOptimizer" and a page header on every Excel sheet, and a "TRIAL" text on the `LABELS` layer of laser / nested-sheet DXF files (never on the cutting layer). The watermark cannot be switched off in the settings.
- **View-only mode:** without an active trial or licence you can still load models, optimise and look at all results, but **PDF, Excel, CSV and DXF exports are blocked**. The export menu shows a lock 🔒 next to them; choosing one opens the licence dialog.
- **Licence bar** (below the toolbar of the task pane): *Trial - N days left · Buy · Enter key*; *Subscription ends on … · Manage* in the last 30 days (also during the 7-day grace period after a missed payment); *View only - exports need a licence · Buy · Enter key* when the trial or the subscription has ended; for a licence that was revoked, belongs to another computer or when the system clock was moved back: the reason and *Licence…*. With an active subscription the bar is hidden.
- **Licence dialog** (ribbon **Licence**, *Tools ▾ → Licence…*, the links in the bar, or **Settings (⚙) → Licence** - since v2.1 the same page is a tab of the settings, so it can be reached from the task pane without an open part): state, customer, key, paid until / days left, how long the licence still works offline (the add-in checks it online about once a day; a licence keeps working offline for up to 14 days), this computer's name and the last online check.
  - **Activate:** paste the key from the purchase e-mail (`CUTO-XXXXX-XXXXX-XXXXX-XXXXX`; spaces, lower case and the letters O / I / L are corrected automatically, a ✓ / ✗ shows whether the key is well-formed) and click *Activate*.
  - **Buy…:** opens the checkout page (choose Single or Company, yearly or, since v2.22, monthly). **Manage subscription** opens the customer portal (invoices, payment method, cancel).
  - **Deactivate this computer:** frees this computer's seat so the key can be activated on another computer (moving a licence: deactivate on the old computer, activate on the new one). At most 3 deactivations per licence and year.
  - **All seats in use:** when a key is activated on another computer while all its seats are taken, the dialog lists the computers that hold them (name, last seen). If one of them is lost or broken, **E-mail me a link to release a computer** sends a one-time link (valid 24 h) to the licence e-mail address; the page behind the link releases the chosen computer (counts towards the 3 transfers per year).
  - **Copy machine ID** (for support) and **Check now** (immediate online check).
- **No connection to the licence server:** the add-in talks to `https://api.cadorix.com` from inside SOLIDWORKS, so a firewall or security software must allow outbound HTTPS (port 443) for `SLDWORKS.exe`. A Windows Firewall rule that blocks SOLIDWORKS shows up in `%APPDATA%\CutOptimizer\load_log.txt` as `SocketException … 10013` (access denied); a proxy or TLS inspection shows up as `WebException[TrustFailure]` or `[ProxyNameResolutionFailure]`.
- Licence files: `%APPDATA%\CutOptimizer\license.dat` and `state.dat`. Do not copy them to another computer - a licence is bound to the computer.

## Updates (v2.0)

- **Check:** about 1½ minutes after SOLIDWORKS has started and then at most once a day, the add-in asks the update server whether a newer version exists (*Settings → Updates → Check for updates automatically*, on by default; channel *Stable* or *Beta*). Nothing is contacted while SOLIDWORKS starts. Only the channel and the installed version are sent. The answer is a release description signed with the Cadorix release key - anything that is not correctly signed is ignored. A version that needs a newer SOLIDWORKS is not offered (the Updates page says which SOLIDWORKS revision it needs).
- **Notification:** a bar in the task pane *Version X is available · What's new · Update…* (important updates in yellow). **×** hides it; it comes back after 7 days for the same version.
- **Update:** *Update…* in the bar or *Settings → Updates → Update* downloads the setup (an active subscription or trial is needed - updates belong to the subscription), shows the progress (*Cancel* possible) and checks the size, the SHA-256 checksum and the digital signature of the setup. Then: *Update X is ready - close SOLIDWORKS, the installation starts automatically, then start SOLIDWORKS again.* The add-in never closes SOLIDWORKS. When you close it, the small helper `CutOptimizerUpdater.exe` runs the setup silently; Windows asks once for administrator permission (UAC). At the next start the status line and the bar show *Updated to version X · What's new*. If the installation did not happen (for example the UAC prompt was declined), the bar says so with a link to the update log - click *Update* again.
- **Files:** downloads in `%LOCALAPPDATA%\CutOptimizer\updates\<version>\` (*Open download folder*), log `%LOCALAPPDATA%\CutOptimizer\update_log.txt`, setup log `setup_log.txt` next to the downloaded setup.
- **Roll back:** the setup of the version you updated from is kept (when that version was itself installed through an update). *Settings → Updates → Roll back to version X* installs it again in the same way (close SOLIDWORKS). Any older `CutOptimizer-Setup-<version>.exe` can also be run by hand - it installs over the newer version.
- **IT-managed installations:** `reg add "HKLM\SOFTWARE\CutOptimizer" /v DisableUpdates /t REG_DWORD /d 1 /f` - users are still told about new versions, but download and installation are disabled in the add-in (*updates are managed by your administrator*); deploy new versions with the silent setup command under *Installation*. Each user can also switch the automatic check off in the settings.
