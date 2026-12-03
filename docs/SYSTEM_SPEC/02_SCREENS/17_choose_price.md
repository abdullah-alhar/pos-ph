# Which price? — {product}

- **Type** dialog
- **Purpose** Select a selling price for an item stocked at more than one price.
- **Used by** Owner or cashier
- **How to reach it** Add a product configured to ask for the price during Billing and with multiple sellable price groups.
- **Where the user goes next** Add the requested quantity using the selected price and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Price choices | Selling price and available units for each group | Rs 500.00 · 4 in stock | First group follows the batch sell order. |
| Explanation | Reason to ask | This item is in stock at more than one price. The first one is the older stock. | Multiple sellable price groups |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Add at this price | Pointer or keyboard | Enter | Add the requested quantity using the selected price and return to Billing. | Selected price group constrains checkout allocation. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Price | Required choice | First group selected initially. | Select a group or cancel. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If only one price is available, there is no question. Stock validation continues after selection.

## Keyboard

First choice selected. ↑ and ↓ change it. Enter confirms; Esc cancels.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Cancel leaves the product unadded.
- The selected group can be too low in stock for the requested quantity.
- Expired batches are excluded when building choices.
- Batches with the same price use a shared group.
- The automatic price mode can divide one request across different prices.

## Open questions

No unresolved behavior identified by source review.
