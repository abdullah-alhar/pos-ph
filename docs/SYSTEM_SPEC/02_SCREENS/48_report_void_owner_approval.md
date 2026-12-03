# Owner approval — void bill

- Type: dialog
- Purpose: Authorize a Cashier's bill void using an Owner PIN.
- Used by: Cashier initiates; an Owner authorizes.
- How to reach it: Submit the reason in the void confirmation while signed in as a Cashier.
- Where the user goes next: Correct PIN proceeds to the void. Cancel or wrong PIN returns to the selected bill without voiding.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Purpose | Explains the requirement for this action | Text | “Voiding a bill needs the owner's PIN.” | Void workflow | Never |
| Owner PIN | Masked value | Secret text | 4-digit PIN | Owner input | Blank at first |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Approve | Enter or choose action | Checks the submitted PIN against active owners | Owner PIN / Cashier workflow | Approval identity is recorded on successful void |
| Cancel | Esc or Cancel | Aborts void | Cashier workflow | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Owner PIN | Secret text, required | Blank | At least four characters in the dialog; hint says “Type the 4–8 digit PIN.” | Approve |

## States

Works offline. Error for a wrong Owner PIN is “Wrong owner PIN.” An Owner signed in directly bypasses this dialog. The PIN is not displayed in plain text.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on the PIN input.

## Rules touched

A Cashier account PIN alone cannot approve a void even if it is valid for sign-in. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Short PIN is rejected within the dialog.
2. Wrong Owner PIN causes an error after submission.
3. Cancel preserves the sale.
4. Active matching Owner authorizes the sale reversal.
5. An Owner does not need a second approver.

## Open questions

None identified in source.
