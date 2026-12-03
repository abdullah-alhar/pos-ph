# Stock in product matches

- Type: popup menu
- Purpose: Choose a matching product for Stock in.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Scan or type a product to add it on Stock in.
- Where the user goes next: Choosing a product returns to the Stock in workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 20 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | units on hand | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product. | Uses the product in Stock in | Both | Does not itself save a bill or delivery |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Scan or type a product to add it | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

## States

No list for a blank search. Unknown submission shows the no-match error on Stock in. Works offline using shop records.

## Keyboard

Up/Down choose a match, Enter adds it, and Esc clears search. Pointer selection adds the chosen product.

## Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank search dismisses matches.
2. More than 20 matches are capped.
3. Exact code can be used before suggestions settle.
4. A sole loose result can be added on Enter without a selected suggestion.
5. Repeat scans create separate entries.

## Open questions

None identified in source.
