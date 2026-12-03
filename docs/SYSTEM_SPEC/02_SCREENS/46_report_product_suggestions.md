# Report product matches

- Type: popup menu
- Purpose: Choose a matching product for Reports.
- Used by: Owner and Cashier.
- How to reach it: Type or scan in Find product sales on Reports.
- Where the user goes next: Choosing a product returns to the Reports workflow.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Suggestions | Matching products | List, at most 8 | Kitten Food 2 kg | Catalogue name or barcode search | Empty field or no matches |
| Match facts | stock quantity | Product data | Kitten Food 2 kg | Catalogue | No matching entries |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Pick result | Choose a suggestion to filter the report, or press Enter in search to run a first-match lookup. Clear the search to dismiss suggestions. | Uses the product in Reports | Both | Does not itself save a bill or delivery |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Find product sales | Text, optional | Blank | Name or barcode | Submit search or pick result depending on screen |

## States

No list for a blank search. No results says “No products match. Try another name or barcode.” Works offline using shop records.

## Keyboard

Choose a suggestion to filter the report, or press Enter in search to run a first-match lookup. Clear the search to dismiss suggestions.

## Rules touched

An exact barcode and better name matches rank ahead of weaker matches. Suggestion limits are per search. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Empty text returns no suggestions.
2. Inactive products are included.
3. Up to eight suggestions are supplied.
4. A search made obsolete by newer text is ignored.
5. Today and Sales retain their own selected product filters.

## Open questions

None identified in source.
