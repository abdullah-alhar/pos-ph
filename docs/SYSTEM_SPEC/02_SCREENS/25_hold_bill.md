# Hold this bill

- **Type** dialog
- **Purpose** Save the current bill temporarily for recall.
- **Used by** Owner or cashier
- **How to reach it** Choose Hold with a current nonempty bill.
- **Where the user goes next** Save a held bill, clear cart and return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Recall guidance | How to retrieve held work | The customer can come back; press F9 to bring the bill back. | Available while accepting a label. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Hold bill | Pointer or keyboard | Enter | Save a held bill, clear cart and return to Billing. | Stores the cart and optional label; increases held count. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Name or note (optional) | Optional text | Blank; leading and trailing spaces are removed. | Enter accepts the label. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Success says “Bill held. Press F9 to bring it back.” Empty current sale says “There is nothing to hold.”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- An unlabeled held bill is displayed as Bill.
- Spaces alone produce no label.
- The original draft is cleared after successful hold.
- Holding does not reduce stock.
- Customer name, phone and note are not part of the stored cart; explicit Hold can leave them attached to the next in-memory sale.

## Open questions

No unresolved behavior identified by source review.
