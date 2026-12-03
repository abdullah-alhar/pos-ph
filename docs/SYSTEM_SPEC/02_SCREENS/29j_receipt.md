# Sale receipt

- **Type** print output
- **Purpose** Provide evidence of a completed or voided sale and its return of change.
- **Used by** Owner or cashier
- **How to reach it** Pay with automatic printing enabled, reprint the last bill, print from Past bills, or run a test from Printer settings or the receipt editor.
- **Where the user goes next** Print after the sale is saved.
- **How often used** Every sale when automatic printing is enabled (estimated).
- **Priority** Critical.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Sale and totals | Bill number, date or time, subtotal, discounts, final total, configured tax and rounding presentation | Bill 1001 and TOTAL Rs 950.00 | Saved sale plus current receipt settings. |
| Sale items | Item name, quantity, price, gross amount, barcode, previous price and discount | 2 × Rs 500.00 | Uses saved sale data. Actual batch and expiry values are unavailable to this printout. |
| Payments and change | Method, reference, tendered cash or applied electronic amount, change and possible balance | Cash Rs 1,000.00 and Change Rs 50.00 | Optional receipt information. |
| Shop information | Shop name, address, phone and email | Sample Vet Pharmacy | Uses current settings on original and reprint. |
| Sale context | Cashier, note, customer placeholder, items or units, savings, optional barcode, QR and signature | You saved Rs 50.00 today! | Receipt configuration controls inclusion. Customer placeholder says Walk-in. |
| Copy or void status | Special marking | COPY or *** VOIDED *** | Voided status takes precedence over the automatic copy marker. |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Automatic print | Via checkout | — | Print after the sale is saved. | Auto-print and a configured printer are required. |
| Reprint | Pointer or keyboard | F10 | Send one copy with the applicable copy or void marking. | Does not open the drawer. |
| Test print | Pointer or keyboard | — | Send sample receipt values. | Printer configuration and permissions apply. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| None | — | — | — |

## States

Saved sales can print locally. Printer settings offer 58 mm and 80 mm paper. The printer may be absent, unresponsive or configured to save a text proof. An automatic print can be silently skipped if printing is off or no printer is selected.

## Keyboard

The originating workflow provides keyboard access. The receipt itself expects no input.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md). The applied receipt design affects the receipt. Its optional tax is calculated as the inclusive share of the paid total. Its optional rounding can change only the displayed amount.

## Edge cases

- Original printing uses the configured 1–3 copies. A reprint always sends one.
- A voided bill can be reprinted.
- A changed receipt design or shop details can affect a reprint of an old sale.
- Automatic drawer opening is possible for cash if enabled, only on the first original copy.
- The print attempt follows sale commit, so failure cannot lose the bill.
- A generic copy marker can be suppressed by the design or replaced by a configured reprint-specific item.

## Open questions

UNKNOWN: Actual output with a physical printer, drawer and special scripts was not checked. CONFLICT: The receipt supports batch and expiry information for items, while real sale receipts do not receive those values.
