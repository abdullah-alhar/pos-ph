# Price lookup

- **Type** dialog
- **Purpose** Read a product’s current selling price and available unit count.
- **Used by** Owner or cashier
- **How to reach it** Submit Check product price and obtain one or more matches.
- **Where the user goes next** Return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Matches | Name, price and sellable quantity | Matches for "Puppy" · Puppy food — Rs 500.00 (4 in stock) | Up to five search matches |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| OK / Close | Pointer or keyboard | Enter | Return to Billing. | No product is added. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only shown when matches exist. Available offline.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Multiple matches are listed.
- A zero sellable quantity can appear.
- Only the selling price is shown for a product with multiple prices.
- Cancelling returns without changing the bill.
- A matched product excluded during a later sale may still have appeared here earlier.

## Open questions

No unresolved behavior identified by source review.
