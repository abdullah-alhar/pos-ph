# Stock in

- Type: screen
- Purpose: Record incoming products, quantities, prices and batch expiry as one delivery.
- Used by: Owner and Cashier.
- How to reach it: Stock in navigation, Ctrl+2, or an assistant link to Stock in.
- Where the user goes next: New supplier creates a supplier. Save delivery can open New price for [product name]. Otherwise it saves and returns to product search.
- How often used: daily (workflow estimate).
- Priority for the user: critical.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Product search matches | Active name and units available | Text and integer | Kitten Food 2 kg · 12 in stock | Catalogue | Empty search or no match |
| Delivery items | Name, quantity, cost, selling price, batch reference, expiry, cost total, margin and validation | Text, integer, date and Rs | 5 units at Rs 400.00 cost, Rs 500.00 selling, 20% margin | Draft and catalogue defaults | None before adding product; margin absent if sale price is zero or cannot be read |
| Delivery totals | Number of entries, combined units and total cost | Integer and Rs | 2 line(s) · 10 units · Rs 4,000.00 | Current draft | Never |
| Recent deliveries | Delivery number, supplier, invoice date and total cost | Text, date and Rs | GRN-00001 · No supplier · 02/12/2026 | Latest 30 by saved record sequence | Before first delivery |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Find and add product | Type or scan, pick suggestion or Enter | Adds a new delivery entry, refocuses quantity | Both | Draft only |
| New supplier | Choose action | Opens New supplier | Both | Supplier saved separately on approval |
| Remove line | Choose action for the item | Removes entry and returns to search | Both / no confirmation | Draft only |
| Save delivery | Ctrl+S or choose action | Checks all entries, asks about price differences where needed, saves and refreshes Recent deliveries | Both / conditional new-price question | Delivery, batches, product stock and prices, stock movements and audit |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Supplier (optional) | Existing active supplier | None at first; previous selection can persist after delivery | Active suppliers in name order | Standard choice navigation |
| Invoice no. (optional) | Text | Blank | Duplicate for same supplier is blocked | Advances field |
| Invoice date | Date | Today | Dates beyond tomorrow are blocked | Standard date entry |
| Scan or type a product to add it | Text | Blank | Existing active product by name or barcode | Submit matching product |
| Qty | Whole number, required | 1 | 1–1,000,000. “Quantity must be a whole number, 1 or more.” | Advance |
| Cost; Selling | Money, required | Product's current prices | Nonnegative. “Type the cost price.” / “Type the selling price.” | Advance |
| Batch no. (optional) | Text | Blank | Up to 60 characters; stored trimmed | Advance |
| Expiry date | Date, optional | Most recent dated batch when that date has not passed | Older than today is blocked. “This expiry date has already passed. Pick the date printed on the pack.” | Date entry or next field |

## States

Empty delivery: “No items yet” and instructions to search or scan. Empty history: “No deliveries yet” and “Saved deliveries appear here.” Search miss: “No product matches “[search]”. Add it in Products first.” Validation can say “Add at least one item.”, “The invoice date is in the future.” or “Invoice [number] from [supplier] is already entered.” A valid save says “[number] saved: [units] units in stock, [amount].” Works offline for both roles. No pagination of the 30 recent deliveries or on-screen note field. The shared error handling covers load and save failures. After success, entries and invoice number are cleared and invoice date resets to today.

## Keyboard

Focus starts at product search. Enter adds the highlighted match, exact barcode, or sole name match. Up/Down choose a suggestion. Esc clears the search. Adding a product moves focus to Qty. Enter in a delivery text field advances to the next focusable field. Ctrl+S starts saving. Remove line is skipped by Tab. No special Delete shortcut was found.

## Rules touched

Each saved delivery item becomes a separate batch. For example, 5 at Rs 400.00 plus 3 at Rs 250.00 yields a delivery total of Rs 2,750.00. Margin is (selling − cost) ÷ selling. Prices under cost produce “below cost!” and can still be saved. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. Missing supplier is allowed and shows as “No supplier” in history.
2. A duplicate scan makes a separate batch entry.
3. For a new delivery with a different price, cancelling the price question preserves the draft.
4. A prior expiry that has passed appears as a hint but is not chosen automatically.
5. An existing number entered without supplier is outside the supplier duplicate check.
6. A switched-off or deleted product is rejected when the delivery is saved.

## Open questions

UNKNOWN: Keyboard-only access to Remove line was not found in authored actions. Actual keyboard navigation among date inputs was not run.
