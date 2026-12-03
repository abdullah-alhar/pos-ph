# Start a new bill?

- **Type** dialog
- **Purpose** Decide whether to hold the current items before starting a new bill.
- **Used by** Owner or cashier
- **How to reach it** Choose New in Billing or invoke New sale when there are items.
- **Where the user goes next** Start a new bill after holding or discarding the current bill according to the choice.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Bill message | Prompt for current items | The current bill has items on it. | Current sale |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Continue | Pointer or keyboard | Enter | Start a new bill after holding or discarding the current bill according to the choice. | Holding creates a held bill; discarding is recorded. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Hold the current bill first (so you can recall it later) | Yes or no | Yes | Enter continues with the chosen setting. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If there are no items, New opens a clean bill immediately. Held success says “Previous bill put on hold.”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Cancel keeps the sale and customer details.
- If checked, customer name is used as the held label when present.
- Hold does not store the customer phone.
- An unchecked choice discards current entries and logs the clear.
- The new bill clears associated customer and note values.

## Open questions

No unresolved behavior identified by source review.
