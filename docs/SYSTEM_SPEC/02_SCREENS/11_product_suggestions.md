# Product suggestions

- **Type** popup list
- **Purpose** Find and add an active product without needing its full barcode.
- **Used by** Owner or cashier
- **How to reach it** Type in Billing and wait for matches, or press Enter on terms with multiple matches.
- **Where the user goes next** Add the chosen product and return to Billing.
- **How often used** Every sale (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Results | Product name, category, generic name, barcode, sellable quantity and price | Puppy Milk Replacer · Rs 900.00 | Generic name and barcode omitted when absent. Ranked, up to 30. |
| Result count | Number of matches shown | 3 found | Only while suggestions are open. |
| Availability | Current sellable quantity | Out of stock | Can show quantity in stock or scarcity. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Add to bill | Pointer or keyboard | Enter | Add the chosen product and return to Billing. | Stock and price group checks apply. |
| Choose | Pointer or keyboard | ↑ / ↓ | Move through results. | No change is saved. |
| Close | Keyboard | Esc | Clear the query and return to Billing. | No change is saved. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Search | Text | Product name or barcode; optional quantity prefix. | An unmatched submission shows a search error. |

## States

Search waits 140 ms after typing and stops outdated requests. Suggestions disappear for a new query or when leaving Billing. No matches are confirmed on submission. Available offline.

## Keyboard

Scan input keeps focus. Arrow navigation begins with the first result selected. Enter submits; Esc clears.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md). An exact barcode is favored by catalog ranking. Enter uses the current selected suggestion if a suggestion is already open.

## Edge cases

- Blank input closes suggestions.
- Multiple matches await selection.
- One match can be added directly by Enter.
- No matches give a clear search error.
- An item removed or switched off after selection fails validation.

## Open questions

No unresolved behavior identified by source review.
