# Change expiry date

- Type: dialog
- Purpose: Correct the expiry date of one batch or clear it for stock that does not expire.
- Used by: Owner and Cashier.
- How to reach it: Choose Change expiry date for a Product batch with units on hand.
- Where the user goes next: Returns to refreshed Product details after saving or back to the existing form on cancellation.
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Batch note | Remaining units and receipt date | Whole number and date | 8 units · received 01 Dec 2026 | Selected batch | Never |
| Expiry date | Current or proposed expiry | Date | 30 Jun 2027 | Selected batch, then user input | Empty when no date exists |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save date | Enter or choose action | Shows “Expiry date changed.” and reloads the product | Both | Batch and audit when date changes |
| Cancel | Esc or Cancel | Returns to the product | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Expiry date | Date, optional | Existing date | “Leave it empty if this stock does not expire.” A historical date can be entered here | Save date from an input |

## States

Works offline. A stale batch returns “That batch no longer exists.” The form stays available to cancel. Saving the same date succeeds without a data change.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

## Rules touched

Choosing a date enables expiry tracking on the product. A previous date is allowed here even though an already-expired date is rejected on a new delivery. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank clears expiry.
2. Same date leaves data unchanged.
3. An older date can mark stock expired.
4. A deleted batch cannot be updated.
5. Other batches of the product retain their dates.

## Open questions

None identified in source.
