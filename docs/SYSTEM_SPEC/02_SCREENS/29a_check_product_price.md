# Check product price

- **Type** dialog
- **Purpose** Look up a price and stock without adding the item to the bill.
- **Used by** Owner or cashier
- **How to reach it** Choose Check product price in Billing.
- **Where the user goes next** Open Price lookup if there is a match.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Guidance | Reason for lookup | Checks price and stock without adding the item to the bill. | Billing workflow |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Look up | Pointer or keyboard | Enter | Open Price lookup if there is a match. | Current bill is unchanged. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Barcode or product name | Optional text | Blank | No lookup is run for blank values. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Unknown input says “No product found for "{query}".”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Whitespace is ignored.
- A blank query returns to Billing.
- One product can still open the results dialog.
- Up to five ranked matches are passed to results.
- A scanner can submit a barcode while the lookup input has focus.

## Open questions

No unresolved behavior identified by source review.
