# Quantity — {product}

- **Type** dialog
- **Purpose** Change the number of units for a selected item.
- **Used by** Owner or cashier
- **How to reach it** Choose Qty or Change quantity or double-click a selected Billing item.
- **Where the user goes next** Return to Billing and update the quantity if valid.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Item and current quantity | Name and quantity | Quantity — Puppy food · 2 | Selected current item |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Set quantity | Pointer or keyboard | Enter | Return to Billing and update the quantity if valid. | Stock and discount checks still apply. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Quantity | Required whole number | Current quantity; 1 through 100,000. | “Type a whole number, 1 or more.” Too high is rejected after the dialog. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The dialog requires a selected item. Successful change recalculates totals. An unavailable amount reports stock status.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Zero is rejected.
- Fractional quantity is rejected.
- Above 100,000 is rejected.
- Quantity above stock warns or blocks depending on settings.
- Reducing quantity below a fixed item discount requires changing that discount first.

## Open questions

No unresolved behavior identified by source review.
