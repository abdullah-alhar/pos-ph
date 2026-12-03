# Owner approval

- **Type** dialog
- **Purpose** Authorize a cashier to change or reopen a paid sale.
- **Used by** Cashier with approval from an active owner
- **How to reach it** A cashier confirms Edit bill or Open for return on a paid sale.
- **Where the user goes next** Validate the PIN; return to Billing with an adjusted sale when approved.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Reason | Approval prompt | Changing a saved bill needs the owner’s PIN. | Cashier confirmed the action. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Approve | Pointer or keyboard | Enter | Validate the PIN; return to Billing with an adjusted sale when approved. | A matching active owner authorizes the void. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Owner PIN | Required masked text | Blank; the prompt asks for 4–8 digits. | Too short says “Type the 4–8 digit PIN.” An unrecognized PIN says “Wrong owner PIN.” |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only displayed when the signed-in user is not an owner. Cancel leaves the original bill untouched.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- A PIN shorter than four is refused before lookup.
- A cashier PIN is not owner approval.
- A wrong owner PIN leaves the sale unchanged.
- Owners skip the approval step.
- Esc returns without any void.

## Open questions

The prompt applies only a minimum-length check before lookup. The verified owner acceptance depends on stored account rules.
