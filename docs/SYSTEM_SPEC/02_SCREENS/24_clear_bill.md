# Clear the current bill?

- **Type** dialog
- **Purpose** Confirm discarding all current bill entries.
- **Used by** Owner or cashier
- **How to reach it** Choose Clear bill in Billing with items.
- **Where the user goes next** Return to Billing with the sale cleared.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item count | Number of entries to remove | All 2 item(s) will be removed from this bill. | Uses entry count rather than total unit count. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Clear bill | Pointer or keyboard | Enter | Return to Billing with the sale cleared. | Records a clear action and removes current customer and note data. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. An empty sale instead says “The bill is already empty.”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- An empty bill skips the question.
- Cancel preserves the sale.
- A held bill elsewhere remains separate.
- This action clears replacement context if editing old items.
- A previous paid bill remains in history.

## Open questions

No unresolved behavior identified by source review.
