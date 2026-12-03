# Export Excel — report

- Type: export output
- Purpose: Save the selected report in a spreadsheet for further review.
- Used by: Owner and Cashier.
- How to reach it: Choose Export Excel in Reports and confirm the save location.
- Where the user goes next: Use the opened file or return to Reports for another export.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Shop and report | Business name, report title and period or as-of timestamp | Text and date | City Vet Shop · Stock on hand | Shop settings and active report | Shop name can be blank |
| Summary | Report totals and counts | Text, integer or Rs | Sales Rs 5,450.00 | Active report | Bills export has no summary |
| Report details | Report-specific entries | Text, integer, date, Rs or percentage | Bill #112 · Cash · Rs 1,000.00 | Active report and current filters | Empty report |
| Format-specific information | All available summary values and filters for populated detail data; many counts and amounts are written as numbers | Varies | As exported | Export rules | Varies |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save and use report | Confirm file location; use an associated application after export | Creates local output and attempts to open it | Role controls report contents | Export file |

## Things the user can enter

No new input in the output. The report and file location are chosen beforehand.

## States

A report without entries can still be saved. Date-like values containing a slash and nonnumeric values are preserved as text. General app errors cover saving or opening the file. Export requires no network for a local destination.

## Keyboard

After saving, keyboard operation belongs to the application opening the output.

## Rules touched

Today exports payment and cashier subtotals plus products, unless one product is selected; that view and Sales output period, bills, units, sales, discounts and Owner profit. Profit outputs products, units, sales, cost, profit and margin. Stock value outputs product, category, quantity and values with cost restricted to Owner. Low stock & expiry outputs product, category, reorder point, quantity and status or date. Bills outputs number, time, cashier, payment summary, units, total and status. Changes and Activity output when, what, who and details. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero-detail report still shows the title and period.
2. Numerical sales and totals can be summed in compatible spreadsheet software.
3. An output with records supports filtering.
4. Cashier output excludes protected values.
5. Some identifier-like all-numeric strings can become numbers.

## Open questions

UNKNOWN: Opening the exported file with installed system applications was not exercised.
