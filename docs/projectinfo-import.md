# Project info import (for ERP / PDM administrators)

CutOptimizer can fill the project fields (project number, name, customer, work order, ...) from a file that your ERP, PDM or a spreadsheet exports. This page describes how the import works and which files it accepts.

> **History.** v1.18 introduced the import (an *Import ▾* menu, files next to the model read automatically). v1.19 switched it off because it was hard to follow what it did. v2.10 brings it back with a preview before anything changes, a table template with the exact column names, and the file next to the model only when switched on.

## How to use it (v2.10)

1. **Project tab → Template…** saves an Excel (or CSV) table: one column per project field, named as the field is shown on the Project tab, and the current values in the first row. Fill it in with one project per row, or give it to whoever sets up the ERP/PDM export.
2. **Project tab → Import from file…** reads the file and opens a preview before anything changes:
   - one row per column of the file: **Column in the file**, **Value in the file**, **Goes to field** (a list: choose another field or *(not imported)*), **Now on the Project tab**;
   - only the ticked values are imported; a value equal to the one on the Project tab is not ticked (*unchanged*);
   - with several projects in the file, the row is found by the match field (default *Project number*) and shown above the table (*Row 2 of 3, found by Project number = CX-12*); when no row matches it is shown in yellow, and **Choose row…** picks another one;
   - columns that fill no field are listed under the table;
   - when you chose a field by hand, **Remember the fields chosen by hand for these column names** adds the column name to the field's *Column names for import* (*Settings → Project data*), so the next import finds it by itself.
3. **Import** writes the ticked values into the fields. They are remembered per model like typed values (yellow, *Reset to source value*); right-click a field → **Clear imported values** removes all imported values of the model.

The **author** is never imported: since v2.0 it is the name typed on the Project tab and applies to all models. A column named *Author* is shown with that note.

AI agents can do the same with the MCP tool `import_project_info` (preview first, `apply: true` imports; see `docs/mcp.md`).

**Preferred route:** if your PDM/ERP already writes the data into SOLIDWORKS custom properties, map the project fields to those properties (field source = custom property name). That needs no files at all. Use file import when the data lives outside the model.

## Supported files

| Extension | Notes |
|---|---|
| `.csv`, `.txt` | delimiter and encoding are detected automatically |
| `.xlsx` | first worksheet only |
| `.xml` | schema 1 (below) or any simple XML |
| `.json` | `cutoptimizer.projectinfo` format or a plain object / array |

Limits: file size at most 10 MB; an `.xlsx` may unpack to at most 50 MB in total; XML files with a DTD / `<!DOCTYPE>` are rejected (security).

## Layouts

Every format is reduced to one of two layouts.

**Key/value (two columns).** Each row is `field name -> value`. Used when the file has exactly two columns and either the header row is `Field;Value` (also `Key`, `Name`, `Polje`, `Feld`, `Champ`, `Campo` / `Value`, `Vrijednost`, `Wert`, `Valeur`, `Valore`, `Valor`), or there is no header at all and every first-column cell is distinct.

```
Field;Value
ProjectNumber;CX-12
Customer;Acme d.o.o.
Work order;RN-2026-0042
```

**Table (header row + data rows).** The first row holds the column names. With one data row it is imported directly. With several rows, CutOptimizer picks the row whose match column equals the current value of the match field on the Project tab (case-insensitive, trimmed). The match column is the configured "match field" including its label and aliases. If no row matches, the user chooses a row in a dialog.

```
WorkOrder,Customer,Date
RN-1,Acme,01.02.2026
RN-2,Beta,05.02.2026
```

Two columns: when both names in the first row are names of project fields (for example `Project number;Customer`), the file is a table with a header row (v2.10). Otherwise a two-column file without a `Field;Value` header is read as key/value pairs. Add a third column or use the `Field;Value` header when in doubt.

Empty values are ignored (they never overwrite a field with an empty text). Names are trimmed; rows without a name are skipped.

## CSV / TXT details

* Encoding: BOM (UTF-8, UTF-16 LE/BE) wins; otherwise strict UTF-8; if that fails, Windows-1250 when the CutOptimizer language is Croatian, else Windows-1252. UTF-8 is recommended.
* Delimiter: `;`, `,`, tab or `|`, chosen from the first lines (the one that gives the same column count on the first five rows). An Excel hint line `sep=;` (or `sep=,` …) as the first line sets the delimiter and is skipped (v2.10).
* RFC 4180 quoting: fields may be quoted with `"`, a quote inside is written `""`, quoted fields may contain the delimiter and line breaks.

## XLSX details

Shared strings (including rich text), inline strings, numbers and booleans are read. Cells with a date number format (built-in 14-22, 45-47 or a custom format with d/m/y) become `dd.MM.yyyy`. Whole numbers have no `.0`. Formula cells use the cached result, so save the workbook in Excel before importing.

## XML

Schema 1 (namespace is optional, `name=` may replace `key=`):

```xml
<?xml version="1.0" encoding="utf-8"?>
<ProjectInfo xmlns="urn:cutoptimizer:projectinfo:1" version="1">
  <Field key="ProjectNumber">CX-12</Field>
  <Field key="WorkOrder" label="Work order">RN-2026-0042</Field>
</ProjectInfo>
```

Other XML is read generically:

* If the root has a repeated child element that has children of its own (`<Projects><Project>...</Project><Project>...</Project></Projects>`), every such element is a row; its attributes and leaf elements are the columns (row matching as for tables).
* Otherwise all leaf elements (and the attributes of the root) become `name -> value` by local element name.

## JSON

```json
{
  "format": "cutoptimizer.projectinfo",
  "version": 1,
  "fields": { "ProjectNumber": "CX-12", "WorkOrder": "RN-2026-0042" }
}
```

A plain flat object (`{"WorkOrder":"RN-9","Customer":"Acme"}`) also works; nested objects/arrays are skipped with a warning. An array of objects is a table (`[{"WorkOrder":"RN-1",...},{...}]`). Numbers and booleans are converted to text.

## Field mapping

After reading, every name is compared with the project fields using a normalized form: lower case, no diacritics (`č` -> `c`, `đ` -> `d`), and without spaces, `_`, `-`, `.`, `/`, `#`, `:`. So `Radni nalog`, `radni_nalog`, `RadniNalog` and `RADNI-NALOG` are the same name.

A name matches a field when it equals (normalized), in this order of priority:

1. the field **Key** (for example `WorkOrder`),
2. the field **Label**,
3. one of the field's **Column names for import** (*Settings → Project data*, separated by `;`; called *Import aliases* before v2.10),
4. for built-in fields, the report label in any of the six languages (en, de, fr, it, es, hr) and the name on the Project tab in every interface language, for example `Broj projekta`, `Projektnummer`, `Kupac`, `Customer`.

The first match wins; a later column for the same field is not imported (shown with a note in the preview). Names that match nothing are listed under the preview. The author field is never matched.

## Sidecar files (file next to the model)

**Off by default since v2.10** (in v1.18 it was on). *Settings → Project data → Read a project file next to the model on every load* switches it on, for an ERP or PDM that writes one file per project. On every model load the file fills the fields without a preview; typed and imported values stay first, and the status line under the fields says which file was read. When the file has several rows and none matches the project, nothing is filled and **Import from file…** opens that file, where the row can be chosen.

CutOptimizer looks for the file in this order (first existing file wins):

1. `<model name>.projectinfo.json`, `.xml`, `.csv`, `.xlsx` in the model's folder (for `Frame.SLDASM`: `Frame.projectinfo.json`, ...),
2. `projectinfo.json`, `.xml`, `.csv`, `.xlsx` in the model's folder,
3. the same `projectinfo.*` in the parent folder,
4. the same `projectinfo.*` in the grandparent folder.

Within one folder the extension order is json, xml, csv, xlsx.

## Templates

**Template…** on the Project tab writes all current fields except the author:

* `.xlsx` (default) and `.csv` (`;`, UTF-8 with BOM): a table, the header row with the field names as shown on the Project tab in the interface language and one row with the current values. When a name would find another field (a custom label equal to a built-in name) or appears twice, the field key is used instead.
* `.xml` and `.json`: the formats above, with field keys.

Templates can be edited, extended with more rows (one project per row) and imported again unchanged. Before v2.10 the CSV template was `Field;Value` with keys and the default file name was the sidecar name, so a saved template was read again on the next load; now the default name is *Project data.xlsx*.
