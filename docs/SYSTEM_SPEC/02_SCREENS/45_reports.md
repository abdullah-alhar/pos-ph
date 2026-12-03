# Reports

- Type: screen
- Purpose: Review sales, stock, changes and saved bills, and export current report data.
- Used by: Owner and Cashier.
- How to reach it: Reports navigation or Ctrl+4. Home, notifications, app search and assistant links can open particular report choices. Open a past bill from Billing to reach Bills.
- Where the user goes next: Search products in Today or Sales, select a bill to review or reprint, request a void, or export to a file.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Today: Today's sales | Sales, bill count, average bill, discounts, void count, payment and cashier subtotals, best-selling products | Rs, counts | Rs 5,450.00 from 3 bills | Completed bills for current shop date, up to 10 products by sales, voids counted separately | Product filter replaces average and breakdowns with units and periods; profit and margin are Owner-only |
| Sales | Sales total, bills, average bill or units and stock for the selected product, discounts, void count, comparative percentage and previous sales when available | Rs, count, percentage | 20% higher than previous day | Selected period, optional product, comparable prior range | Profit Owner-only; trend absent when both periods have zero sales |
| Sales by period | Hour, day, or month with value and details of bills, units, sales, discounts and profit when allowed | Period, count, Rs | 2 bills, 3 units, Rs 2,300.00 | Saved completed sales for selected dates and product | In an hourly detail list, periods with no bills are omitted; profit Owner-only |
| Profit | Sales, average bill, discounts, profit, margin, void count, payment and cashier breakdown, product units, sales, profit and margin | Rs, integer, percentage | Rs 500.00 profit, 25% margin | Sales, attributed cost and discounts | Owner only |
| Stock value | Number of active products, total units, total value at selling price and Owner's value at cost; active product name, category, qty, values | Text, count, Rs | 12 units at Rs 800.00 each | Catalogue and stock | Cost is Owner-only |
| Low stock & expiry | Counts of low and out-of-stock products; quantities already expired and expiring within 60 days; low records by product, category, quantity and reorder threshold; expiry records by product, batch, units and expiry date | Count and date | 4 units, batch LOT-92, expiry 30 Jun 2027 | Active-product inventory and dated batches | Each list has a separate empty state |
| Discounts & prices | Counts of changes, discounts and voids; event time, action, operator and details | Count and text | Item discount requested by cashier | Logged price changes, discounts, voids and related changes | No matching events |
| Activity log | Event, sign-in and wrong-PIN counts, and time, action, operator and details per entry | Count and text | Signed in · Kasun | Activity records | Owner only |
| Bills list | Number, date/time, cashier, payment methods, total and any Voided status | Number, date/time, text, Rs | #112 · Cash + Bank | Historical bill snapshot and payment records | No bills match the active date or number |
| Selected bill | Number, time, cashier, void status and reason; product, quantity, unit price, gross, prior price if changed, item discount if positive; subtotal, discounts, total, payment methods, references and tendered amounts, change if positive | Number, date/time, text, Rs | 2 × Rs 500.00, total Rs 1,000.00 | Selected saved bill and historical line and payment snapshots | No bill chosen |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Switch report | Choose Today, Sales, Profit, Bills, Stock value, Low stock & expiry, Discounts & prices or Activity log | Reloads requested report | Profit and Activity log Owner-only | Nothing |
| Set dates | Choose period, Before/After, or From/to dates and presets as offered | Recalculates values and shown records | Both where report available | Nothing |
| Find product sales | Type name or scan, choose suggestion or Enter for first lookup | Applies one product in Today or Sales; All products clears it | Both | Nothing |
| Open a product from a sales overview | Select product in overview | Opens that product's sales breakdown in Today or Sales | Both where report available | Nothing |
| Find and view a bill | Enter a number or date range; select a match | Shows bill information and available actions | Both | Nothing |
| Reprint | Choose Reprint on selected bill | “Bill #[number] sent to the printer.” or “No receipt printer is set up (Settings → Printer).” | Both | Receipt print job when configured |
| Void bill | Choose on a completed bill | Opens reason then Owner approval for Cashier | Owner or Owner PIN | Sale status and restored stock after confirmation |
| Export PDF or Export Excel | Choose action, then system file dialog | Saves and attempts to open output | Unavailable while the report is loading | Exported file |
| Try again | Choose after report load error | Refreshes report | Both where report available | Nothing |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Report choice | Choice | Today at session/view creation | Eight choices; role restrictions above | Standard choice navigation |
| Sales period | Choice | Day | Day, Week, Month, Year, Pick dates | Standard choice activation |
| From / to | Date | Today at view creation | Date-enabled reports; changing one date beyond the other moves its counterpart. Presets include Today, Yesterday, This week, This month, Last month | Standard date entry |
| Find product sales | Text, optional | Blank | Product name or barcode; includes switched-off products | Enter picks first result |
| Find bill | Text, optional | Blank | Exact bill number, optional #; numeric search ignores date range | Live updates |
| Activity search | Text, optional | Blank at first | Free text in activity report | Live updates |

## States

Loading uses “Working out the report…”. Failure says “The report could not load” with “The report could not be loaded. Try refreshing.” and “Try again”. No sales says “No sales in this period” and gives period- or product-specific guidance. “Nothing is low”, “Nothing expires soon”, “No changes in this period”, “No bills” and “Choose a bill” cover other empty states. Stock value has no dedicated empty-state message. Profit, cost values and Activity log are restricted as indicated. Reports work offline; saving a file requires a writable location and opening it requires an associated app. Bills normally show newest records first with a limit of 200, and the list has no paging action. Changes and Activity show up to 5,000 newest events. Stock sorts by name. Expiry entries sort by date and product name.

## Keyboard

Ctrl+4 opens Reports. Enter in Find product sales chooses the first match. Tab enters the available choices and controls. Standard list selection applies to bills and product overview. No dedicated export or Delete shortcut was found. A scanner feeds the focused search field.

## Rules touched

Today uses the shop date. Monday begins a week. For preset periods, the end of the current period is limited to today. An exact numeric bill search ignores dates. Voided bills are excluded from sales totals. For example Rs 2,000 minus Rs 1,200 attributable cost is Rs 800 profit before other applicable sales adjustments. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Zero completed bills results in zero sales and empty breakdowns.
2. Typing #112 can find an older bill outside the chosen period.
3. A voided bill stays visible and can be reprinted; Void is unavailable.
4. Previously sold, switched-off products can still be selected for sales reporting.
5. A Cashier cannot open Owner report choices through normal navigation.
6. A report can be exported when it has no records.
7. Opening an export can fail after the file was already saved.

## Open questions

CONFLICT: The stock report binds expired quantity but reserves zero space for it, and Stock value export omits it. Use Low stock & expiry for explicit expired counts. UNKNOWN: Windows behavior for keyboard-only selection and switching periods was not exercised.
