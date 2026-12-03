# VetPOS labels

- Type: print output
- Purpose: Produce label copies for stock and scanning.
- Used by: Owner and Cashier.
- How to reach it: Confirm printing in the system printer chooser opened from Labels.
- Where the user goes next: Use the printed labels on products. Return to Labels to change the next print job.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Shop name | Optional business name | Text | City Vet Shop | Shop settings | Field disabled or value blank |
| Product name | Optional catalogue name | Text | Kitten Food 2 kg | Selected product | Field disabled |
| Price | Optional selling price | Rs | Rs 5,450.00 | Current default price from billing or catalogue fallback | Field disabled |
| Barcode | Optional barcode and its human-readable value | Code and text | 2000000000015 | Product primary barcode | Disabled or blank; plain text fallback where encoding fails |
| Media | Format and capacity | Dimensions and copy count | A4 and 24 stickers | Chosen Paper value | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Review and print | Labels, then confirm printer | Produces the prepared labels | Both | Printed label job |

## Things the user can enter

Inputs are chosen in Labels. No additional entry on the output.

## States

A4 offers 24 labels at 70 × 37 mm each, 40 at 52.5 × 29.7 mm, or 65 at 38.1 × 21.2 mm. Roll media carries one 50 × 25 mm or 38 × 25 mm label per page. Barcode may be missing while the other enabled fields still print. If all content fields are disabled, configured copies can still be sent.

## Keyboard

None on the output. Ctrl+P opens its printer step from Labels.

## Rules touched

For 25 labels using 24-per-sheet media, two sheets are sent. Products are emitted in draft order with their requested copies. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank shop name is omitted.
2. Product without barcode can still have a price label.
3. Unencodable barcode can fall back to its text.
4. Long product names may appear abbreviated in the output.
5. Copy counts above one page use more pages.

## Open questions

UNKNOWN: Physical alignment and readability for specific printer and stock combinations were not tested.
