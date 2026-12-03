# Price — {product}

- **Type** dialog
- **Purpose** Override the selected item price on the current bill.
- **Used by** Owner
- **How to reach it** Choose Price or Change price in Billing with a selection.
- **Where the user goes next** Apply to the current item and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Shelf price | Original sale item price | Shelf price Rs 500.00. This changes the price on this bill only; it is saved with your name. | Selected item’s price at addition |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Change price | Pointer or keyboard | Enter | Apply to the current item and return to Billing. | Owner only. A difference is recorded. Catalog price is unchanged. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Price for this bill (Rs) | Required money | Current selling price; up to Rs 100,000,000.00 and two decimals. | “Type a price like 450 or 450.50.” Invalid discount instructs “Remove the discount first.” |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. A cashier invoking the shortcut sees “Changing prices needs owner permission.” A changed item price may show a confirmation message.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Zero is accepted.
- Negative and excessive values are rejected.
- More than two meaningful decimal places is rejected.
- A discount above the new total prevents the change.
- Returning to the shelf price clears the changed state and, where applicable, is logged.

## Open questions

No unresolved behavior identified by source review.
