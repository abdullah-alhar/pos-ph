# Remove this item?

- **Type** dialog
- **Purpose** Confirm removal of one selected sale item.
- **Used by** Owner or cashier
- **How to reach it** Choose Remove with an item selected and Confirm remove enabled.
- **Where the user goes next** Remove the item and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item | Quantity and name | 2 × Puppy food | Selected sale item |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Remove | Pointer or keyboard | Enter | Remove the item and return to Billing. | Updates totals and the unfinished cart. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is skipped when confirmation is disabled.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- With no selection nothing is removed.
- Cancel keeps the item.
- Removing the only item empties the bill.
- Next selection is the nearest remaining item.
- An excessive bill discount can be cleared after removal.

## Open questions

No unresolved behavior identified by source review.
