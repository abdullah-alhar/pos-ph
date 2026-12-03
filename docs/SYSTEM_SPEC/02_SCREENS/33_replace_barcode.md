# Replace the barcode?

- Type: dialog
- Purpose: Confirm replacing an existing primary barcode in the current product draft.
- Used by: Owner and Cashier.
- How to reach it: Choose Generate on a product form that already has a primary barcode.
- Where the user goes next: Return to the editor with the previous value on cancel or a generated value on approval.
- How often used: occasional (workflow estimate).
- Priority for the user: occasional.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Existing barcode | Value currently entered | Text | 2000000000015 | Product draft | Never |
| Message | “This product already has [barcode].” | Text | This product already has 2000000000015. | Existing value | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Make a new one | Enter or choose action | Puts generated value in draft | This is the confirmation / both | Changes become effective for the product on save |
| Cancel | Esc or Cancel | Keeps previous value | Both | Nothing |

## Things the user can enter

No fields.

## States

The prompt is immediate and works offline. The generation step can fail through general application error handling.

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

## Rules touched

With a blank barcode, Generate skips this question. The generated value creates no product association until save. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Blank values bypass the prompt.
2. Cancel keeps the prior barcode.
3. A generated value can be edited before save.
4. Closing the product editor discards the pending association.
5. Additional barcodes are separate from the primary value.

## Open questions

None identified in source.
