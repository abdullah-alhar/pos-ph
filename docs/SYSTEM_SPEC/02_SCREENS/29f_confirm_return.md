# Return items from bill {number}?

- **Type** dialog
- **Purpose** Open a paid bill as an adjusted sale for an item return.
- **Used by** Owner or cashier
- **How to reach it** Choose the corresponding action for a paid sale in Past bills with no current items.
- **Where the user goes next** Continue to owner approval if needed, then reopen the remaining items in Billing.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Original bill | Number, previous total and explanation | Bill 1001 (Rs 950.00). Stock goes back automatically and the edit is logged. | Saved sale |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Open for return | Pointer or keyboard | Enter | Continue to owner approval if needed, then reopen the remaining items in Billing. | Immediately voids the original and returns recorded stock once approved. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- Cancel leaves the original bill paid.
- A cashier must supply the owner PIN.
- An existing current bill stops the operation before this step.
- The original stays in history with a void reason.
- Abandoning the adjusted bill does not reinstate the original.
- Items with no linked product identifier are skipped when recreating the bill.

## Open questions

CONFLICT: Guidance refers to settling only the difference or refunding. No dedicated refund or computed difference is recorded here; checkout takes payment for the adjusted bill.
