# Take payment

- **Type** dialog
- **Purpose** Record cash or electronic payments and finish the current sale.
- **Used by** Owner or cashier
- **How to reach it** Choose Pay on a nonempty bill.
- **Where the user goes next** Confirm a fully paid amount or accept a part payment. Returns to Billing after full payment.
- **How often used** Every sale (estimated).
- **Priority** Critical.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Total to pay | Current amount due and item or unit counts | Rs 950.00, 2 items, 3 units | Current sale |
| Subtotal / Item discounts / Bill discount | Breakdown of charges and reductions | None for zero discount | Current sale totals |
| Paid by | Payment method | Cash / Card / Bank transfer | Defaults to cash |
| Payment entries | Committed method, amount, optional reference and removal action | Card (1234), Rs 450.00 | Visible after part payment |
| Still to pay / Change | Outstanding amount or change due | Rs 500.00 / Rs 50.00 | Updated from current entries and typed amount |
| Cash choices | Exact amount and next useful denominations | Rs 950.00, Rs 1,000.00 | Enabled for cash with outstanding total. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Pay and print | Pointer or keyboard | Enter | Confirm a fully paid amount or accept a part payment. Returns to Billing after full payment. | Sale saves before any printing. Auto-print must be enabled. |
| Pay remainder as cash | Keyboard | F12 | Finish by recording exact cash for the outstanding balance. | Calculates remainder from already committed amounts. |
| Choose Cash, Card or Bank transfer | Pointer or keyboard | C / K / B | Choose a method. Card and bank fill in the outstanding value. | No connection to a bank or payment terminal is called. |
| Apply, choose or remove bill discount | Pointer or keyboard | Enter in Discount field | Recalculate the outstanding amount; successful application deletes accumulated payment entries. | Values are reflected in the underlying current bill immediately. |
| Back to bill | Pointer or keyboard | Esc | Return to Billing before sale commit. | Payment entries are discarded. Applied bill discount remains. |
| Remove part payment | Pointer | — | Remove the selected payment entry and update remaining amount. | No sale is saved yet. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Payment amount | Rs with up to two decimals | Cash initially blank; noncash starts at remainder. | “Type an amount like 5000 or 5000.50.” |
| Reference or last 4 digits (optional) | Optional text | Blank, used for card or bank. | Stored as a reference if payment is accepted. |
| Bill discount | Rs or percent | Starts with current discount. 5%, 10%, 15% and 20% are offered. Blank clears. | Enter applies; changed text also applies on loss of focus. |

## States

If cash is short, the system tells the user what remains. Empty first payment can settle the exact amount. Empty after a part payment gives “Still to pay {amount}. Type the amount received, or press F12 to take the rest in cash.” Cash overpayment gives change. Card and bank cannot exceed the bill. Offline payment recording is supported.

## Keyboard

Focus starts at the amount. C, K, B select methods unless focus is in reference or discount. Enter confirms payment except when applying a discount. Esc goes back. A scanner can type into the focused input.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md). Rs 450.00 by card on a Rs 950.00 sale leaves Rs 500.00; Rs 550.00 cash then returns Rs 50.00 change.

## Edge cases

- A zero total can finish without a positive payment entry.
- Deleting a part payment can restore a balance.
- Applying discount after part payment resets the entries.
- First empty amount accepts exact payment; later empty amount with balance is blocked.
- F12 after partial payments takes the exact remainder in cash.
- A printer error does not roll back a completed sale.

## Open questions

CONFLICT: “Pay and print” is the exact action label. Actual printing depends on Auto-print and a configured printer.
