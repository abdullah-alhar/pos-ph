# Billing

- **Type** screen
- **Purpose** Make, hold, correct, or complete a sale.
- **Used by** Owner or cashier
- **How to reach it** Choose Billing or New sale. Recalled bills, replacement bills and new sales also return here.
- **Where the user goes next** Resolve a barcode or open search results. Add one unit unless a quantity was supplied.
- **How often used** Every sale (estimated).
- **Priority** Critical.

## Information shown

| Item | Meaning and type | Example or format | Source and conditions |
|---|---|---|---|
| Amount due | Money after item and bill discounts | Rs 950.00 | Current sale totals |
| Current bill | Distinct item count and total quantity | 2 items · 3 units | Current entries |
| # / Item / Price / Qty / Total | Each item’s sequence, name, unit price, count and amount | 1 / Puppy food / Rs 500.00 / 2 / Rs 1,000.00 | Price and product from the sale, barcode and changes when present |
| Subtotal / Item discounts / Bill discount | Pre-discount gross and reductions | Rs 1,000.00 / Rs 20.00 / Rs 30.00 | Only nonzero discount categories appear |
| Held | Count of held bills | 2 | Held bills across users |
| Edit or return progress | Original bill number and whether editing or returning | Editing bill 1001. The customer already paid Rs 500.00. | Appears when an old bill is opened for replacement |
| Bill saved | Number, sale total and change | Bill #1001 saved | Appears after successful payment while the current sale is empty |

## Things the user can do

| Action | How | Shortcut | Outcome and confirmation | Permission or saved effect |
|---|---|---|---|---|
| Scan or search | Pointer or keyboard | F2 / Enter | Resolve a barcode or open search results. Add one unit unless a quantity was supplied. | The current draft is saved shortly after the change. |
| Pay | Pointer or keyboard | F12 | Open Take payment. Save when fully paid, then return here and print if configured. | Requires items. Payment, stock and sale are saved together. |
| Qty / adjust quantity | Pointer or keyboard | F3 / + / − | Prompt for a whole quantity or add or subtract one. | Quantity is checked against available stock and discount. |
| Price | Pointer or keyboard | F4 | Change the unit price for the current sale. Direct price entry accepts on Enter or when focus leaves. | Owner only. Restoring the previous input with Esc avoids a change. |
| Discount | Pointer or keyboard | F5 / F6 | Set or remove an item discount or a bill discount. | Change is recorded. |
| Remove | Pointer or keyboard | Delete | Remove the selected item, with confirmation if configured. | Recalculates totals. |
| Hold / Held / New | Pointer or keyboard | F8 / F9 / Ctrl+H / Ctrl+N | Save for later, recall a held bill or start a new sale. | An existing sale must be resolved before recall. |
| Past bills / Reprint / Open last bill | Pointer or keyboard | F7 / F10 / Ctrl+L | Search history, print the latest own bill, or inspect it. | No sale change for viewing or reprinting. |
| Edit last bill | Pointer or keyboard | Ctrl+E | Open latest own bill in Past bills edit mode. | Owner only for this shortcut. |
| Add customer / Check product price | Pointer or keyboard | Ctrl+K / Ctrl+P | Enter optional customer details or look up prices without adding. | Customer details are written into the sale note on payment. |
| Open cash drawer / Lock screen / Clear bill | Pointer or keyboard | Ctrl+D / Ctrl+Shift+L / Ctrl+Delete | Request the drawer, lock or switch cashier, or confirm clearing. | Drawer requires owner. Manual drawer and clear actions are recorded. |
| Pick batch | Keyboard | Ctrl+B | Choose a batch price for the selected item. | Stores a price group for allocation. |
| All keys / Ask AI | Pointer or keyboard | F1 / Ctrl+J | Open keyboard help or the assistant. | AI depends on connection and configuration. |

## Things the user can enter

| Input | Type and requirement | Default and allowed values | Validation and Enter |
|---|---|---|---|
| Barcode or product name | Optional text until committed | Blank. Enter a barcode or product terms. | Enter submits. F2 selects current search. |
| Quantity prefix | Optional positive whole number | 3*kitten adds 3 units. 3* changes the selected item to 3. | Enter with quantity only requires a selection. |

## States

Empty state says “Scan a barcode or type a product name”. Loading product results runs locally. An unmatched value says “Nothing found for ‘{value}’. Check the name or scan again.” A changed discount or stock count may produce a warning. After save, “Scan the next item to start a new bill” and “Print again” are available. First use for the session can offer draft recovery. Payment and local printing work offline. Bills exceeding 300 entries are rejected at checkout.

## Keyboard

Focus starts at scan input and usually returns there after actions. ↑ and ↓ choose a search suggestion if suggestions are open, otherwise select a bill item. With an empty scan input, + and − adjust quantity and Delete removes. Esc clears search or closes suggestions. Tab follows the available actions. Barcode scans use ordinary typed input and Enter. There is no verified timing discriminator.

## Rules touched

See [business rules](../05_BUSINESS_RULES.md). Two units at Rs 500.00 minus Rs 20.00 item reduction and Rs 30.00 bill reduction produce Rs 950.00 due. Checkout rechecks sellable stock even when earlier entries passed.

## Edge cases

- Repeated scans merge into an eligible entry for the same product and price group. An entry with a price override or discount is excluded from that merge.
- A batch expiring today is sellable. An already expired batch is excluded.
- Depending on settings, a stock shortage warns and continues or rejects the action.
- Removing an item that makes a fixed bill discount too large can remove the discount and show a warning.
- Printer failure after checkout keeps the sale and offers F10 to retry.
- The explicit hold action does not clear customer and note values from the active session, so a following bill can inherit them.

## Open questions

UNKNOWN: Physical scanner handling, focus behavior with real devices, and the displayed state after an abrupt stop inside the draft-save delay were not exercised.
