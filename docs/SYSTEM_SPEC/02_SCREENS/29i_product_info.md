# {Product name}

- **Type** dialog
- **Purpose** Inspect a selected product and its batch details.
- **Used by** Owner or cashier
- **How to reach it** Inactive. The operation is defined with no reachable action in Billing.
- **Where the user goes next** Return to Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Stock summary | Shelf price and on-hand units | Shelf price: Rs 500.00 · Stock: 4 | Current product |
| Batches | Batch identification, expiry, units and price | Batch P25 · Exp 02/12/2026 · 4 units · Rs 500.00 | Shows positive quantities when batch records exist. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Close / Done | Pointer or keyboard | Enter | Return to Billing. | Read-only. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If missing, “Product details not found.” With no batch records, “No batch records on hand.”

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Missing product exits before showing details.
- Zero-quantity batches are omitted.
- Undated batches say “No expiry”.
- Missing batch identifier uses a dash.
- The command has no supported visible entry.

## Open questions

No unresolved behavior identified by source review.
