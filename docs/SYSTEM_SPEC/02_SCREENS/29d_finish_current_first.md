# Finish this bill first

- **Type** dialog
- **Purpose** Protect active items when an old bill is requested for change or return.
- **Used by** Owner or cashier
- **How to reach it** Request an old-bill edit or return while a current bill already contains items.
- **Where the user goes next** Return to Billing to pay or hold the current sale.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Reason | What the user must do | Pay or hold (F8) the bill on screen, then open the old bill again. | Current sale is nonempty. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| OK | Pointer or keyboard | Enter | Return to Billing to pay or hold the current sale. | No old sale is changed. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Skipped when there are no current items.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Cancel or OK has no effect on the past bill.
- Paying can clear the way for a second attempt.
- Holding can clear the way for a second attempt.
- Printable history remains available during the active bill.
- No owner approval is requested until the current bill is resolved.

## Open questions

No unresolved behavior identified by source review.
