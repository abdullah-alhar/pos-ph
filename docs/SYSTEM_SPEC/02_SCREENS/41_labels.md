# Labels

- Type: screen
- Purpose: Prepare shelf and product labels and send them to a selected printer.
- Used by: Owner and Cashier.
- How to reach it: Labels navigation, Ctrl+8, Print barcode labels in Search, or an assistant link.
- Where the user goes next: Print labels opens a system printer chooser; cancel returns to Labels.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Items to label | Product name, barcode, selling price and label count | Text, Rs and integer | Kitten Food 2 kg · 2000000000015 · Rs 5,450.00 · 12 | Catalogue, billing price and draft | No chosen product |
| Print quantity summary | Label count and sheet count if applicable | Integer | 25 labels · 2 sheet(s) | Copies and paper option | Never |
| Preview (first page) | Result with selected sheet or roll and enabled fields | Print preview | Four product facts per label with all options enabled | Current draft and shop settings | Uses a sample product if print count is zero |
| Search results | Product name and current catalogue price | Text and Rs | Kitten Food 2 kg · Rs 5,450.00 | Catalogue | No matches |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add product | Enter or select a product | Adds stock-based copies or increases existing product by one | Both | Draft only |
| Give barcode | Choose when product has none | Assigns scannable in-store barcode; “[product] now has barcode [barcode]. It scans at billing.” | Both | Product barcode |
| Remove; Clear the list | Choose action | Discards selected product or all planned labels | Both / no confirmation | Draft only |
| Change options | Select paper and content choices | Refreshes quantity and preview | Both | Draft only |
| Print labels | Ctrl+P or choose action | Opens printer chooser after checking number of copies | Both | Sends label output after printer confirmation |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add its labels | Text | Blank | Product name or barcode | Add selected result or exact barcode |
| Labels | Nonnegative whole number per product | Stock quantity, minimum 1 on first add | Effective values 0–500. Invalid input gives zero. Values greater than 500 are limited to 500 | Ordinary field navigation |
| Paper | Choice | A4 sheet · 24 labels (70 × 37 mm) | A4 sheets for 24, 40, 65 labels; 50 × 25 mm and 38 × 25 mm roll | Standard choice navigation |
| Shop name, Product name, Price, Barcode | Independent choices | All on | Any can be disabled | Standard choice activation |

## States

“No labels yet” explains scanning or searching and stock-based quantity. Empty or all-zero quantities can show “Add products and the number of labels first.” Missing barcode warns “Some products have no barcode; their labels print without one (use “Give barcode”).” Unknown product shows “No product matches “[search]”.” Works offline. Successful print submission shows “[count] label(s) sent to [printer].”

## Keyboard

Focus starts in the search field. Enter adds the highlighted product or exact barcode. Up/Down choose suggestions. Esc clears search. Ctrl+P starts printing. Tab moves through available actions. No special Delete binding was found.

## Rules touched

An initial selection with 12 units suggests 12 copies; adding the same product again gives 13. Quantities above 500 per product count as 500. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. A zero-stock product starts at one label.
2. Missing barcode can be assigned and printed in the same session.
3. A missing barcode can also be intentionally omitted.
4. Repeated add increments copies by one.
5. All-zero copies still leave products in the draft but block Print.
6. When no planned copies exist the preview uses “Royal Canin Kitten 2 kg” as sample data.

## Open questions

UNKNOWN: Printer behavior, barcode readability across media, and timing with consecutive scans were not tested.
