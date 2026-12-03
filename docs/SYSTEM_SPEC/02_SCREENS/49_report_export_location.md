# Reports — save exported report

- Type: dialog
- Purpose: Choose the filename and destination for a report export.
- Used by: Owner and Cashier.
- How to reach it: Choose Export PDF or Export Excel for the active report.
- Where the user goes next: Confirm to create and open the chosen output. Cancel returns to Reports.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Proposed output filename | Text, report name plus ISO date or range | Stock-on-hand-2026-12-02 | Active report and dates | Never |
| File type | Export format | Choice supplied by app | PDF file or Excel file | Chosen export action | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save | System action | Writes export, says “Saved [filename]”, and attempts to open it | Format chosen in Reports; system destination confirmation | Report file |
| Cancel | System action | Closes the save dialog | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| File name and destination | File path, required | Suggested report name and dates, with chosen file type | Must be writable; native file dialog rules apply | System behavior |

## States

Local export works offline. File write or opening errors are surfaced through general app error handling. The data available for export follows the report's role restrictions.

## Keyboard

Keyboard behavior comes from the operating system. No export shortcut was found in Reports.

## Rules touched

The output uses the active report data, filter and report selection at the moment export is chosen. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Cancel creates no file.
2. Empty report can be exported.
3. Unavailable location can prevent writing.
4. No associated app can prevent opening a saved file.
5. Cashier export excludes protected profit and cost values.

## Open questions

UNKNOWN: Exact system wording for name collisions and confirmation, default path, and associated app behavior were not tested.
