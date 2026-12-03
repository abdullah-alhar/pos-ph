# New price for [product name]

- Type: dialog
- Purpose: Set how the current and incoming stock will price at billing.
- Used by: Owner and Cashier.
- How to reach it: Save delivery when a product's incoming price differs from sellable stock already on hand.
- Where the user goes next: Confirm each question in turn and save the delivery when all required decisions exist. Cancel to return to Stock in without saving.
- How often used: occasional (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| On-hand stock count | Unexpired, sellable quantity | Integer | 6 | Current batches | Never |
| Existing prices and new price | Comparison needed to choose a policy | Rs | Rs 400.00 / Rs 450.00 vs Rs 500.00 | Current batches and incoming entry | Never |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Change all stock to [amount] | Choose first option then Use this / Enter | Old and new stock sells at new price | Explicit choice / both | Delivery, stock prices and audit on successful final save |
| Keep the old price until the old stock is sold | Choose then Use this / Enter | Billing sells old stock at its price before new stock | Explicit choice / both | Delivery and price policy on successful final save |
| Ask at billing | Choose then Use this / Enter | Cashier selects price when billing the product | Explicit choice / both | Delivery and price policy on successful final save |
| Cancel | Esc or Cancel | Aborts current save attempt | Both | Nothing from the draft |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Price policy | One of three required choices | First option | Change all, keep old until sold, ask at billing | Use this |

## States

Appears only after draft fields validate and only if existing sellable units have a different price. Works offline. The delivery can still fail validation after choosing a policy. The draft is retained on cancel.

## Keyboard

Focus starts on the options. Up/Down changes the choice. Enter or Use this confirms. Esc cancels.

## Rules touched

For example, if 6 units sell at Rs 400.00 and new stock sells at Rs 500.00, keeping the old price lets the 6 sell at Rs 400.00 before the new price applies. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero sellable stock skips the dialogue.
2. Expired stock alone cannot trigger the question.
3. Unchanged price skips the question.
4. Several affected products yield separate choices.
5. Repeated product entries use the last incoming price for the question.
6. Cancelling any question prevents the entire attempt from being saved.

## Open questions

None identified in source.
