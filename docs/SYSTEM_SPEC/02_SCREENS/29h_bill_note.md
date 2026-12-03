# Add note to bill

- **Type** dialog
- **Purpose** Enter optional information that can be printed with the sale.
- **Used by** Owner or cashier
- **How to reach it** Inactive. The operation is defined with no reachable action in Billing.
- **Where the user goes next** Keep a trimmed note and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Current note | Optional text | Customer will collect tomorrow | Current sale note |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Save note | Pointer or keyboard | Enter | Keep a trimmed note and return to Billing. | Records a note action. Printing requires the note field in the receipt design. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Bill note (prints if receipt has {note}) | Optional text | Current note or blank | Blank clears. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Defined success text is “Bill note saved.” or “Bill note removed.”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Blank clears the note.
- A note is trimmed.
- The note is outside the saved cart.
- Notes print only where configured.
- The command has no supported visible entry.

## Open questions

No unresolved behavior identified by source review.
