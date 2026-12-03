# Discount — {product}

- **Type** dialog
- **Purpose** Set, preview or remove a discount.
- **Used by** Owner or cashier
- **How to reach it** Choose Discount for a selected item.
- **Where the user goes next** Recalculate the current sale and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Gross for selected item | Quantity multiplied by price | 2 × Rs 500.00 = Rs 1,000.00 | Selected sale item |
| Discount type | Available ways to discount | Rs off each; Rs off the line; % off | Current or first option |
| Preview | Calculated discount and resulting amount | No discount. | Updates as the input changes. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Apply | Pointer or keyboard | Enter | Recalculate the current sale and return to Billing. | Discount change is recorded. |
| Remove discount | Pointer | — | Clear the discount and return to Billing. | Available when a discount exists. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Discount | Optional money or percentage | Existing amount or empty. Blank and zero remove. Rs off each; Rs off the line; % off. | A valid amount has at most two decimal places and cannot exceed the applicable total. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. Rs 10.00 off each of 2 units is Rs 20.00 off.

## Keyboard

Focus begins in Discount. Tab selects the next discount type, Shift+Tab goes back, and typing % selects percent. Enter applies; Esc cancels.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Empty or zero removes the discount.
- A negative value is invalid.
- More than 100% is invalid.
- A fixed amount that exceeds the applicable total is invalid.
- A 100% discount is valid and can reduce the applicable amount to zero.

## Open questions

No unresolved behavior identified by source review.
