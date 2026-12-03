# Add customer

- **Type** dialog
- **Purpose** Associate optional customer details with the current bill.
- **Used by** Owner or cashier
- **How to reach it** Choose Add customer in Billing.
- **Where the user goes next** Return to Billing and show customer set or cleared.
- **How often used** Occasional (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Guidance | Purpose of inputs | Optional customer name or phone for this bill. | Billing workflow |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Save | Pointer or keyboard | Enter | Return to Billing and show customer set or cleared. | At checkout the details are written into the sale note. |
| Cancel | Pointer or keyboard | Esc | Return to the previous workflow. | Cancels this action. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Customer name | Optional text | Current name or blank. | No required format. |
| Phone number | Optional text | Current phone or blank. | No phone format check. |

## States

Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “Customer set: {name or phone}” follows a save with details. “Customer cleared.” follows clearing both fields.

## Keyboard

Tab moves between available actions. Enter accepts the current input or default action when present. Esc cancels. Scanner keystrokes follow the focused input; this dialog has no scanner-specific routing.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md).

## Edge cases

- A name alone is accepted.
- A phone alone is accepted.
- Spaces are stripped and blank values clear.
- The information does not create or match a customer record.
- The data is not in draft recovery or in the held cart.

## Open questions

No unresolved behavior identified by source review.
