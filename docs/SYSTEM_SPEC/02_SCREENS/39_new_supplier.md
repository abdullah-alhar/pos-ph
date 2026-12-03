# New supplier

- Type: dialog
- Purpose: Create an active supplier for this and later deliveries.
- Used by: Owner and Cashier.
- How to reach it: Choose New supplier in Stock in.
- Where the user goes next: On success Stock in refreshes suppliers, selects the new supplier and shows “Supplier added.”
- How often used: occasional (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Proposed supplier | Name, phone and address | Text | City Pet Supplies | Current input | Blank at start |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add supplier | Enter or choose action | Creates and selects the supplier | Both | Supplier record |
| Cancel | Esc or Cancel | Returns to delivery | Both | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name | Text, required | Blank | Up to 120 trimmed characters. “Enter the supplier's name.” | Submit |
| Phone; Address | Text, optional | Blank | Trimmed if present; stored empty if blank | Submit |

## States

Works offline. Duplicate: “The supplier "[name]" already exists.” Validation keeps the dialog available.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found. Focus starts on Name.

## Rules touched

Net new suppliers are active and available immediately. Later cancellation of the delivery does not undo supplier creation. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank name is rejected.
2. Existing name is rejected.
3. Phone may be blank.
4. Address may be blank.
5. The supplier stays saved if the delivery is later abandoned.

## Open questions

None identified in source.
