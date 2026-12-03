# Pick batch — {product}

- **Type** dialog
- **Purpose** Choose the batch price group for a selected item.
- **Used by** Owner or cashier
- **How to reach it** Select a Billing item and invoke Pick batch.
- **Where the user goes next** Apply the chosen selling price and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Choices | Selling price, on-hand units and expiry | Rs 500.00 · 4 left; Expires 02/12/2026 | Sellable batches sorted by expiry; undated after dated. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Use batch | Pointer or keyboard | Enter | Apply the chosen selling price and return to Billing. | Uses a price group so several equally priced batches may fill the request. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Batch | Required choice | First sellable batch selected. | Expired batches and zero quantity are excluded. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. No batches gives “No batches available for this item.” No sellable ones gives “No sellable batches on hand.”

## Keyboard

First choice selected. ↑ and ↓ select another. Enter accepts; Esc cancels.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Same-price batches can share the selection result.
- A batch expiring today is included.
- No expiry sorts after dated choices.
- Stock can change between choosing and paying.
- Selected selling price is applied even though the exact physical batch is not reserved.

## Open questions

CONFLICT: The wording offers an exact batch. Only the chosen selling price group is carried to checkout.
