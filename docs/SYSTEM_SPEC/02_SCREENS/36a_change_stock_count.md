# Change stock of this batch

- Type: dialog
- Purpose: Correct a batch count and record why stock changed.
- Used by: Owner.
- How to reach it: Choose Change count on an existing Product batch with units on hand.
- Where the user goes next: Returning after a successful correction reloads the Product and batches.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Batch reference | Batch number, receipt date and units on hand | Text, date and whole number | LOT-92 · received 01 Dec 2026 · 8 on hand | Selected batch | Identifier falls back to a dash |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save change | Enter or choose action | Shows “Stock changed and logged.” | Owner | Batch, product stock, movement and audit |
| Cancel | Esc or Cancel | Returns to the Product editor | Owner | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Change (e.g. -2) | Nonzero signed whole number, required | Blank | “Type a number like -2 or 5.” A negative result for remaining stock is blocked | Save change |
| Reason | Text, required | Blank | “Write why the stock is changed (e.g. "expired, thrown away").” | Save change |

## States

Works offline. A failed correction says “That batch no longer exists.” or states how many units remain available to subtract. Cashiers have no Change count action.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts in Change.

## Rules touched

For example, 8 with a change of −2 becomes 6. An upward correction beyond the stored received quantity also raises that quantity to the new remaining count. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero change is rejected.
2. A positive correction is accepted.
3. A reduction past current stock is blocked.
4. A correction to zero removes the batch from the editor's active batch list.
5. An empty reason is blocked.
6. A Cashier has no count correction action.

## Open questions

None identified in source.
