# Add this product? / Save the changes?

- Type: dialog
- Purpose: Confirm the product name and selling price before saving through the Enter workflow.
- Used by: Owner and Cashier.
- How to reach it: Press Enter at the final Product editor field.
- Where the user goes next: Return to the editor on cancellation or validation error. A newly added product opens the next New product form.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Preview | Trimmed product name and entered selling price | Text and Rs | Kitten Food 2 kg · Rs 5,450.00 | Unsaved product information | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Add product / Save | Enter or choose action | Saves through product validation | This is the confirmation / both | Product and opening stock if entered |
| Cancel | Esc or Cancel | Returns to draft | Both | Nothing |

## Things the user can enter

No fields. The values come from the editor.

## States

The prompt is immediate. Validation follows confirmation and appears in the editor. After a successful new-product save the app shows “Saved. Type the next product.” This works offline.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

## Rules touched

The dialog does not validate prices itself. A saved new product can lead directly to another blank form. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. An invalid price stays as entered in the prompt.
2. Cancel preserves the unsaved draft.
3. Missing category is caught on save.
4. Successful edit keeps the saved product open.
5. Duplicate barcode is caught only after submitting.

## Open questions

None identified in source.
