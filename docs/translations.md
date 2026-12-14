# CutOptimizer translations

CutOptimizer has six built-in languages: English, German, French, Italian, Spanish and Croatian.
Further languages come from **translation files**: one plain UTF-8 text file per language. A text that a
file does not translate is shown in **English**, so a language can be added step by step.

Shipped translation files: **Polish** (`pl.txt`), **Czech** (`cs.txt`), **Portuguese** (`pt.txt`, Brazilian usage), **Turkish** (`tr.txt`), **Russian** (`ru.txt`), **Chinese Simplified** (`zh.txt`), **Chinese Traditional** (`zh-tw.txt`, Taiwan usage), **Japanese** (`ja.txt`) and **Korean** (`ko.txt`).

## Where the files are

| Location | Used for |
|---|---|
| [`lang/<code>.txt`](../lang) in this repository | The shipped languages. Each release of the add-in embeds these files. `en.txt` is the English reference with every key. |
| `%APPDATA%\CutOptimizer\lang\<code>.txt` on your PC | Testing your work without a build. A file there replaces the shipped file with the same `@code`. Restart SOLIDWORKS to read it again. |

A file may also exist for a built-in language (for example `de.txt`). Its texts then win over the built-in ones,
which allows fixing a term without waiting for a release.

## Contributing a correction or a new language

1. **Correction:** edit the line in `lang/<code>.txt` and open a pull request. Say where in the add-in the text appears if you know it.
2. **New language:** copy `lang/en.txt` to `lang/<code>.txt`, change the four header lines and translate the texts. You can stop at any point: untranslated lines can be left in English or left empty.
3. **Test:** put the file in `%APPDATA%\CutOptimizer\lang\`, restart SOLIDWORKS and choose the language in *Settings → Languages and units*.
4. Open a pull request. The file ships with the next release.

## Format

```
# Comment
@code = pl
@name = Polski
@culture = pl-PL
@date = dd.MM.yyyy

UxNoModel = brak modelu
Report.MaterialSpecification = Specyfikacja materiałów
Profile.Square tube = Rura kwadratowa
Angle.Same = Ten sam
GeometrySummaryFormat = \sGeometria: {0} brył w {1} częściach, blachy: {2}.
```

- **Header:**
  - `@code`: language code, ISO 639-1 (`pl`, `cs`, `pt`, `tr`, `uk` …). It is stored in the settings.
  - `@name`: the language's name in that language. It appears in the language lists.
  - `@culture`: .NET culture used for numbers and the ANSI code page of CSV imports (`pl-PL`, `uk-UA` …).
  - `@date`: date format on the reports, a .NET custom format.
  - `@shortdate` (optional): date format in the interface, for example the licence dialog. Defaults to `@date`.
- **Texts:**
  - Each text is one line: `Key = text`. One space after `=` is layout, not part of the text.
  - **Keep** `{0}`, `{1}` … and units such as `[mm]` exactly. Write the unit as `mm` in every script: the add-in writes `mm` next to numbers itself (for example "bar 6000 mm").
  - **Escapes:** `\n` new line, `\r` carriage return, `\t` tab, `\\` backslash, `\s` space at the start or end of a text.
  - An empty text (`Key =`) means "not translated yet" and shows the English text.
  - Lines starting with `#` are comments.
- **Key groups:**

  | Key | What it translates |
  |---|---|
  | `UxNoModel`, `Optimize` … | Interface texts. |
  | `Report.<field>` | Report headings, e.g. `Report.CuttingPlan`. |
  | `Profile.<English name>` | Profile types: `Profile.Square tube`, `Profile.HEA profile` … |
  | `Angle.<Same\|Opposite\|Out of Plane\|None>` | Angle directions. |

  The translated words for *Purchase* / *Inventory*, profile types and angle directions are also recognised when
  CutOptimizer reads settings, imports or the grids in that language.

## Scripts and PDF

- The PDF reports and the laser PDF use the built-in Helvetica when WinAnsi (plus č ć đ) can show a text.
- Any other text is written in an embedded **subset of Arial / Arial Bold** from the Windows font folder. If Arial lacks a character, **Segoe UI Symbol** is used instead (for example ✓).
- Embedded text stays selectable and copyable.
- Chinese, Japanese and Korean text is written in an embedded subset of a Windows CJK font, chosen by the script and the report language:
  - Chinese Simplified: Microsoft YaHei (fallback SimSun); Chinese Traditional: Microsoft JhengHei (fallback MingLiU);
  - Japanese: Yu Gothic (fallback MS Gothic); Korean: Malgun Gothic (fallback Gulim).
- **Supported:** Latin (Polish, Czech, Turkish, Portuguese …), Cyrillic, Greek, Chinese, Japanese and Korean.
- **Not supported yet:** scripts that need shaping, such as Devanagari, Arabic and Hebrew.
- Number formats: the decimal separator follows the language's `@culture` (comma for `pl-PL`, `tr-TR` …, point for `en-GB`, `zh-CN`, `ja-JP` …), in the interface and in the reports.
