# Past bills

- **Type** dialog
- **Purpose** Find an old bill, inspect the saved details, print it again or request correction or return.
- **Used by** Owner or cashier
- **How to reach it** Choose Past bills in Billing. Ctrl+E as owner starts edit mode with latest own bill selected if there is one.
- **Where the user goes next** Print the selected bill and return to Billing.
- **How often used** Daily (estimated).
- **Priority** Important.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Matches | Bill number, date and time, cashier, payment methods, total and whether voided | Bill #1001 · Cash · Rs 950.00 | Newest first, up to 200. |
| Bill detail | Number, date/time, cashier, status, note and void reason | Paid or Voided | Shown on selection. Missing cashier may be blank. |
| Items and totals | Saved name, quantity, unit price, original price if overridden, discount, item amount, subtotal, total, payments and change | 2 × Rs 500.00 | Original sale facts; optional amounts shown when present. |
| Dates | Today, Yesterday, Last 7 days, Last 30 days | Today | Relative to shop date. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Reprint | Pointer or keyboard | Enter | Print the selected bill and return to Billing. | Voided bills can also be printed. |
| Edit bill | Pointer or keyboard | F2 | Request an edit for a paid bill. Enter also does this in edit mode. | Owner or owner PIN. |
| Return items | Pointer or keyboard | F4 | Request reopening the sale for a return. | Owner or owner PIN. |
| Search and inspect | Pointer or keyboard | ↑ / ↓ | Filter and inspect a sale. | Read-only. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Search | Optional text | Blank; can enter number with optional #. | Only exact numeric bill number changes the search query. |
| Date range | Choice | Today | Owner and cashier can select; no dedicated keyboard binding found. |

## States

No results gives “No bills match "{query}".” or “No bills for these days.” Errors use general error handling. A voided bill cannot be edited or returned here. Available offline.

## Keyboard

Search initially gets focus. ↑ and ↓ choose a match. F2 edits, F4 requests a return, Enter selects the default action, Esc closes.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md). A lookup for #1001 can find that number outside the chosen date range. A text-only term does not apply an item or customer filter.

## Edge cases

- A voided sale remains inspectable and printable.
- A missing cashier does not remove the bill.
- Existing current bill blocks editing or return after selection.
- An owner PIN is requested when a cashier confirms change or return.
- An initial older bill can show its details even if Today’s matches exclude it.
- Past-bill printing can report “sent to the printer” even when a failure warning was already shown.

## Open questions

CONFLICT: The dialog promises a search by bill number, customer or item. Only exact bill number search is implemented. The owner approval tooltip accompanies actions that can open the approval step for cashiers.
