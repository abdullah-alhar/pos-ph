# Remove [product name]?

- Type: dialog
- Purpose: Review the effect of removing a product before confirming.
- Used by: Owner.
- How to reach it: Choose Remove for an existing Product as Owner.
- Where the user goes next: On success, returns to Products. A switched-off product can be opened again under Switched off.
- How often used: rare (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name | Product considered for removal | Text | Kitten Food 2 kg | Open product | Never |
| Consequences | Unused products can be deleted; product history is retained by switching products off | Text | Find it under Switched off after removal | Product history rule | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Remove product | Enter or choose action | Deletes unused product or switches an existing historical product off | This is the confirmation / Owner | Catalogue change and audit |
| Cancel | Esc or Cancel | Keeps product and editor | Owner | Nothing |

## Things the user can enter

No fields.

## States

Works offline. Cashiers get “Only the owner can remove products.” Success says “[name] deleted.” or “[name] taken off sale (it has history). Find it under Switched off.” A missing product says “That product no longer exists.”

## Keyboard

Tab and Shift+Tab stay within the dialog. Enter submits from an input; Esc cancels. Space can activate a focused action. No separate scanner routing was found.

## Rules touched

A bill or stock history prevents deletion. An inactive historical product can be enabled again via For sale. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Product never stocked or sold is removed permanently.
2. Products with sale history remain identifiable in old bills.
3. A stock movement alone can preserve the product.
4. An already inactive historical product reports that it is already removed from sale.
5. A Cashier sees the Owner restriction before the prompt.

## Open questions

None identified in source.
