# Home

| Detail | Description |
|---|---|
| Type | screen |
| Purpose | See today’s shop position and reach work that needs attention. |
| Used by | Owner and Cashier; destinations follow role visibility |
| How to reach it | Sign in, select Home or use its shortcut. |
| Where the user goes next | See actions below. |
| Frequency and priority | Each sign-in and throughout the day, important. |

## Information shown

| Item | Meaning and source | Type and format | Example | When absent |
|---|---|---|---|---|
| Date | Shop’s current business date | Weekday and DD/MM/YYYY | Wednesday, 02/12/2026 | Available from the clock |
| Sales today | Today’s sale overview | Rs with two decimals | Rs 14,250.00 | A dash can appear while loading |
| Bills today | Today’s counted bills | Whole number | 21 | A dash can appear while loading |
| Low stock | Count across eligible low stock products | Whole number | 8 | A dash can appear while loading |
| Stock attention | Up to five low-stock results with name, stock and reorder point | List | Puppy feed, 2 units, reorder at 5 | No qualifying products |
| Expiry attention | Up to five upcoming expiry entries from the 30-day query | Product, date, time remaining | Example medicine, 22/12/2026 | No qualifying batches |
| Held bills | Up to five from held list with identifying label, time and amount | List | Courier pickup, Rs 8,700.00 | No held bills |
| Recent bills | Up to five from the past seven days through today, sorted by saved sale order | Bill number, tender, amount | 105, Cash, Rs 900.00 | No matching bills |

## Things the user can do

| Action | Key or pointer | Result | Confirmation and stored effect |
|---|---|---|---|
| Start sale or open work destination | Ctrl+1 for Billing; choose or use destination key | Opens matching area | Owner-only destinations hidden for Cashier |
| See stock or expiry details | Choose alert or product | Opens filtered Products or Reports | No change to shop records |
| Recall held bill | Select held bill | Opens Billing and recalls as applicable | May require replacing active bill |
| See recent bill | Choose a recent bill | Opens Reports → Bills with matching number | No change to shop records |

## Things the user can enter

- None.

## States

- Loading can show a dash before values arrive. “Stock levels and expiry dates look healthy.” applies when no such entries are listed. “No bills yet. Start a sale.” is available for an empty bill list. Errors can offer Retry.

## Keyboard

Ctrl+0; arrows move among destination choices; Tab and Enter navigate and activate. See [Keyboard and scanner](../06_KEYBOARD_AND_SCANNER.md).

## Rules touched

See [Business rules](../05_BUSINESS_RULES.md) for the limits, default values and examples behind this behavior.

## Edge cases

- A zero-sales day can show zero.
- Low stock count can exceed its five displayed entries.
- A held bill can need confirmation before replacing a current bill.
- Restricted destinations are omitted.
- Old bills outside the recent range may still be found elsewhere.

## Open questions

None identified in the source review.
