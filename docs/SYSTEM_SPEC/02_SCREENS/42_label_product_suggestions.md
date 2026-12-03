# Labels product matches

- Type: popup menu
- Purpose: Choose a matching product for Labels.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Scan or type a product to add its labels on Labels.
- Where the user goes next: Choosing a product returns to the Labels workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 20 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | current catalogue price | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product. | Uses the product in Labels | Both | Does not itself save a bill or delivery |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add its labels | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

## States

No list for a blank search. Unknown submission shows “No product matches “[search]”.” Works offline using shop records.

## Keyboard

Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product.

## Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank search hides suggestions.
2. Exact barcode can resolve even if no suggestion is ready.
3. Results exclude switched-off products in the standard catalogue search.
4. Repeat selection increases label copies.
5. The eventual label price uses the billing default when available.

## Open questions

None identified in source.
