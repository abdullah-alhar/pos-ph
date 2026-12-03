# Business rules

70 rules are grounded in the current implementation. Examples illustrate the rules. Source IDs correspond to [Developer Notes](17_DEVELOPER_NOTES.md).

## Price, discounts and stock selection

| Source ID | Rule | Example |
|---|---|---|
| B01 | Money accepts Rs and commas and rejects negative input, over two decimal places, or over Rs 100,000,000. | Rs 1250.50 and 1,250.50 give the same amount. |
| B02 | Calculated money rounds halfway values away from zero to two decimals. | 5% of Rs 10.10 is Rs 0.51. |
| B03 | Billing quantity is a whole number from 1 to 100,000. Checkout requires 1–300 bill entries. A charged unit price can be zero. | 301 entries cannot be saved. |
| B04 | Item gross is quantity times charged unit price. Subtotal is the sum of item gross amounts. | Two items charged Rs 400.00 each add Rs 800.00 to subtotal even if the original unit price was Rs 450.00. |
| B05 | Item discounts may be an amount off each unit, an amount off the entire item entry, or a percentage. Blank and zero remove the discount. | Three units at Rs 100.00 with Rs 10.00 off each give Rs 270.00, versus Rs 290.00 if taken once. |
| B06 | A fixed or percentage bill discount applies after item discounts. | Rs 1,000.00 less Rs 100.00 in item discounts, then 10% off, gives Rs 810.00. |
| B07 | Discounts cannot exceed 100% or the amount they apply to. Positive inputs have at most two decimal places. An item change that invalidates an existing bill discount clears it and warns the user. | A Rs 150.00 discount is cleared when the eligible bill amount falls to Rs 100.00. |
| B08 | Bill discount shares are proportional to each eligible item amount. Whole-cent remainders go to greatest fractions first, with earlier bill entries winning ties. | Rs 0.01 shared across two equal items is assigned to the earlier one. |
| B09 | Changing a unit price directly in Billing requires the owner. An incompatible existing item discount must be removed first. | The owner cannot reduce one item to Rs 80.00 while its discount is Rs 100.00. |
| B10 | Confirming item removal follows a setting, on by default. Clearing an active bill explicitly requires confirmation. | Canceling confirmation keeps the item and totals. |
| B11 | Product submission uses the selected suggestion if present, then exact barcode, then text matches. Unknown input stays available for correction. | An unrecognised code adds nothing and produces a search error. |
| B12 | A repeat of the same product and price group merges with an existing entry only if that entry has its original price and no item discount. | The second scan usually raises quantity to two. An already discounted entry stays separate. |
| B13 | A batch must have positive remaining stock. Its expiry must be today or later, or absent. | On 02/12, a batch dated 01/12 is excluded and a batch dated 02/12 can sell. |
| B14 | First expiry supplies the sale first. Undated batches follow dated batches. Ties use received time, then batch identifier. | Two units expiring 05/12 and five expiring 10/12 supply three units as two plus one. |
| B15 | For multiple eligible stock prices, Ask at billing prompts for a price. Otherwise Billing may split the quantity across prices by expiry. A single stock price is used directly. With no eligible stock, the default is the product-level price. | Two units at Rs 90.00 in the first group and five at Rs 110.00 supply three units as two at Rs 90.00 plus one at Rs 110.00. |
| B16 | Pick batch sets a selling-price group and charged price. Checkout uses first expiry within the group. | Selecting either of two batches priced Rs 110.00 leaves the same price group. |
| B17 | Stock is checked at entry and again at checkout. Checkout prevents two entries using the same units. | Two entries requesting four units each from five eligible units cannot both complete under default settings. |
| B18 | Above-stock selling defaults off. When enabled, shortage units have no batch allocation, reduce product stock, use product-level cost and are logged. Expired batches are excluded. | Three units sold with one eligible unit record one batch deduction and two unallocated deductions. |

## Payment and sales history

| Source ID | Rule | Example |
|---|---|---|
| B19 | Payment inputs must be positive, have up to two decimals and fit the amount ceiling. Cash, Card and Bank transfer can be mixed. Non-cash combined payment cannot exceed what the bill costs. | A Rs 1,000.00 bill refuses Rs 1,050.00 by Card alone. |
| B20 | Cash applies up to the amount due after non-cash payments. Cash overpayment becomes change. Card and Bank transfer can record an optional reference. | Rs 1,000.00 due, Rs 400.00 Card plus Rs 700.00 cash records Rs 600.00 cash applied and gives Rs 100.00 change. |
| B21 | A bill must be fully paid before checkout. Empty amount with Enter can take the initial exact due. After partial payment, type the amount or press F12 to take the remainder in cash. A zero-total sale can have no payment record. | Rs 250.00 still due after Card can be covered with F12 exact cash. |
| B22 | Cash suggestions use exact due and up to four distinct higher ceilings drawn from increments of Rs 100, 500, 1,000, 5,000 and 10,000. | For Rs 620.00 due the choices are 620, 700, 1,000, 5,000 and 10,000 rupees. |
| B23 | Changing the bill discount during payment clears entered payment entries. Canceling payment leaves the sale unsaved. | After entering Rs 400.00 by Card, applying a discount requires re-entering payment. |
| B24 | Bill numbers start at 1001. Retrying the same bill attempt returns the existing sale. The number, sale, stock movements, audit and removal of the cashier's draft are saved together. | Retrying a saved attempt returns bill 1001 and does not deduct stock again. |
| B25 | Sale items save the product's current name and main barcode, charged and original prices, discounts and batch cost. Costs for shortages use current product cost. | Two units costing Rs 200.00 and Rs 225.00 contribute Rs 425.00 to the saved sale cost. |
| B26 | Historical bills use saved item facts, and can still be read when user details or payment records are absent. A missing cashier name is empty in the basic bill read. | Renaming the current product leaves the old bill name intact. |
| B27 | A saved sale note combines optional replacement reference, customer name or phone, and free text. Customer details have no separate account. | A bill note can identify Savi and include “Deliver tomorrow.” |
| B28 | One draft is maintained per user. Edits schedule a save after about 400 ms, and an empty cart clears the draft. Billing can offer a restored draft when first shown in the account session. | A two-item saved draft is recoverable after reopening. The last change can be lost if power fails before it saves. |
| B29 | A nonempty bill can be held with an optional label. Holds contain the cart, total, item count and creator. Recall consumes the hold. Customer and note details, tender and replacement reference are outside the saved cart. | A recalled two-unit cart retrieves those entries. Check customer details separately. |
| B30 | A saved sale can be voided once, with a reason and owner authority. The Reports prompt requires at least three characters. Cashiers need an active owner's PIN. The void restores originally allocated stock while preserving sale and payment records. | A two-unit bill returns two units to its original batch. The operator handles customer money separately. |
| B31 | Editing or returning through Past bills requires an empty current cart. The original is voided first and a replacement opens. Actual settlement is manual and the new bill receives a new number. | Rs 1,000.00 replaced by Rs 700.00 requires an operator-managed Rs 300.00 refund. Abandoning replacement leaves the original voided. |
| B32 | The separate Return item action passes the selection into the edit path without acting on the chosen Past bills action. The Return action entered from Past bills explicitly selects the return path. | Selecting Print when entering from standalone Return item still leads to bill-change confirmation. |
| B33 | Searching by numeric bill number can ignore dates and accepts an optional #. The active cashier's most recent saved sale is the fallback for Last bill and Reprint last. | Searching #1042 locates that bill even when outside the chosen dates. |

## Catalog and stock management

| Source ID | Rule | Example |
|---|---|---|
| B34 | An active product name must be unique against other active products, is trimmed and required, and allows 120 characters. A category that exists is required. | Two active items with the same product name are refused. |
| B35 | Main and alternate codes are checked for clashes across products. The optional main code allows up to 40 characters. Alternates are trimmed and deduplicated. | An alternate already used by another product's main barcode prevents saving. |
| B36 | In-store codes have 13 digits, start with 200, include a check digit, and are checked against existing codes. | Sequence number 1 gives 2000000000015. |
| B37 | Product costs and prices are nonnegative and within the money ceiling. Reorder levels cannot be negative. Optional medicine details are capped at 120 characters for generic name and species, and 60 for strength and form. | An empty strength is absent. Rs 12.345 is rejected as a price. |
| B38 | Product removal requires an owner. Sales or stock history changes removal to deactivation. A never-used product and its alternate codes can be deleted. | A product sold once can be removed from sale with its past bills intact. |
| B39 | Catalog matches exact barcode or all search words among name, generic name, main code and category. Ranking prefers exact barcode, full name prefix, word starts and other matches. Standard Billing and stock searches exclude inactive products. | “kitten salmon” can find “Salmon Kitten Food.” Billing asks for up to 30 matches, Stock in and Labels for 20 each. |
| B40 | A category name is required, unique and up to 60 characters. A supplier name is required, unique and up to 120. New categories have sort order 99. Supplier phone and address are optional. | A delivery with an unknown supplier can leave that choice blank. |
| B41 | A goods receipt needs at least one active product. Supplier is optional. If supplier and invoice number are given, their combination cannot have been entered before. | HP-182 cannot be recorded twice for Hill Pet Supplies. |
| B42 | Stock in takes 1–1,000,000 units per entry. Prices are nonnegative with two decimals. Batch number allows 60 characters. Expiry is optional and must be today or later. Invoice date can be at most tomorrow. | On 02/12 an invoice dated 04/12 or a batch dated 01/12 is rejected. |
| B43 | Goods receipt numbering starts at GRN-00001. Each receipt entry makes a batch. The total is unit cost times quantity summed for all entries. Receipt, inventory and batch movements save together. | Five units costing Rs 150.00 add Rs 750.00 in invoice cost and five on hand. |
| B44 | When an incoming price differs from eligible stock, choose reprice all stock, keep prices with automatic expiry-order selection, or ask at billing. Where a product appears repeatedly on the delivery, its last entered price is used for comparison. | Incoming stock at Rs 120.00 and on-hand stock at Rs 100.00 trigger a price decision. |
| B45 | Changing the product-level selling price in Products leaves existing batch prices to determine billed prices until stock repricing or a sale override. | Changing the product price to Rs 120.00 can leave a batch selling for Rs 100.00. |
| B46 | Batch adjustment requires the owner and a reason. Quantity cannot go below zero, and an upward correction can increase recorded received quantity. Expiry changes are logged and can clear the date. | Removing four from a batch with three on hand is refused. |
| B47 | Low stock requires an active product, a positive threshold and stock at or below it. Zero or less among qualifying products triggers the out-of-stock notice. | Three units at threshold three qualify. Zero units at threshold zero are excluded from this notice. |
| B48 | The standard expiry horizon includes the next 30 days and expired quantities still on hand for active products. | On 02/12/2026 a 30-day search includes 01/01/2027 and previously expired dated stock still on hand. |

## Reports, dates and permissions

| Source ID | Rule | Example |
|---|---|---|
| B49 | Reports use the computer's time zone and include both selected dates up to the midnight following the final date. | 23:59 on 02/12 is in 02/12. Midnight at 03/12 is in 03/12. |
| B50 | Completed sales contribute to sales, discounts, cost, units and payments. Voids count separately. Profit is sales less cost. Average bill divides sales by completed bills. Margin divides profit by sales and is shown to one decimal. | Rs 2,000.00 from two sales with Rs 1,200.00 cost gives Rs 800.00 profit, Rs 1,000.00 average and 40.0% margin. Zero sales yield zero average and margin. |
| B51 | Payments group by method and count distinct bills per method. Cashier reporting groups by displayed name. A product filter uses sold units, saved item totals and allocated discounts and omits payment breakdown. | A split cash and Card bill counts once for each method. |
| B52 | Whole-shop subtotal uses charged prices. Product-specific subtotal uses original prices. | Overriding Rs 450.00 to Rs 400.00 can show subtotal of Rs 450.00 when filtered by product and Rs 400.00 for the same complete bill in whole-shop reporting. |
| B53 | Sales reporting groups one day by hour, dates up to 92 days apart by day, and longer ranges by month. Empty periods show zero. A day includes at least 08:00 through 20:00. | A zero-sales day still has thirteen standard hourly values. |
| B54 | Inventory value uses each on-hand batch price or cost times quantity. Expired stock can contribute to recorded stock value. Its quantity is identified separately. | Two units at Rs 150.00 cost plus three at Rs 200.00 cost give Rs 900.00 inventory value at cost. |
| B55 | Changes and Activity requests each have a 5,000-entry limit with latest first. Activity can search the summary. Some report functions and financial details are restricted to the owner. | The owner can see cost and profit figures in applicable reports. |
| B56 | First setup creates an active owner only if there are no users. Username accepts 2–40 letters and digits, period, underscore and hyphen. Full name is required, trimmed and limited to 80 characters. | n.perera is valid. n perera is invalid. |
| B57 | PINs require 4–8 digits. Only the owner maintains user accounts and must leave at least one active owner. Leaving PIN blank on edit keeps the existing PIN. | Disabling the last active owner is blocked. |
| B58 | Five wrong login attempts lock that username for 30 seconds. Success resets attempts and records the time. Unlock and owner approval use separate checks. | Five failed sign-ins with the same username make it wait 30 seconds. |
| B59 | Home, Billing, Stock in, Products, Labels, Reports and AI Assistant are available to both roles subject to their own controls. Settings and Bill editor require Owner. | A cashier can reach Billing and Reports on sign-in. |
| B60 | Auto-lock uses configured idle minutes and zero disables it. Unlock checks the active user's PIN. Switching user returns to sign-in. | A configured five-minute interval triggers lock after qualifying inactivity. |

## Printing, backups and assistance

| Source ID | Rule | Example |
|---|---|---|
| B61 | New-sale printing uses one to three copies, and can open the cash drawer once if cash was applied. A reprint uses one copy without opening the drawer. Printing follows sale save. | An initial three-copy cash sale can request the drawer once. A print error leaves the bill available to reprint. |
| B62 | Receipt tax calculates an included tax component for printing. Optional receipt rounding reports nearest whole rupee and the difference. Checkout still uses the exact cents total. | Rs 110.00 at 10% included tax shows Rs 10.00 tax. Rs 100.50 can print Rs 101.00 with a Rs 0.50 adjustment. |
| B63 | Optional printed savings include positive price reductions times quantity plus item and bill discounts. An individual printed item amount is before its share of the bill discount. | Two units reduced from Rs 450.00 to Rs 400.00 with a Rs 50.00 bill discount can show Rs 150.00 savings. |
| B64 | Saving a receipt design requires visible Items and Total and recognised receipt elements. Empty QR is a separate check. Printing substitutes Classic for an absent, unreadable or elementless design. | Hiding all Total elements blocks a save. An empty QR does not by itself block the save. |
| B65 | Bill editor keeps up to 100 working snapshots, checks dirty design recovery about every 10 seconds, and keeps up to 30 saved versions. Identical consecutive versions are skipped. | An older snapshot restores receipt content. Separate shop and printer entries are outside that snapshot. |
| B66 | Labels use the default sellable price or the product price. Missing product codes are assigned in-store codes. Copies begin at recorded stock or one, whichever is greater, with a 500 effective cap per item. | Zero stock gives one copy by default. An entry for 600 copies yields 500. |
| B67 | Automatic backup defaults on. The first scheduled check is about 20 seconds after launch, then hourly. A closing backup runs if the last automatic or manual copy is at least 24 hours old or absent. | Yesterday's copy made 20 hours ago can satisfy the closing check while the scheduled check still creates today's copy. |
| B68 | Backup retention defaults to 30 ordinary copies and actual pruning clamps to 3–365. Owner restore verifies the chosen copy and creates a safety copy first. The newest five copies made before updates or restores are retained separately. | Restoring yesterday's copy first creates a pre-restore copy of today's data. |
| B69 | Shared notices cover eligible low or out-of-stock inventory and holds older than two hours. Owner notices include missing or more than two-day-old verified backups and today's price changes, discounts and voids. | A 09:00 hold qualifies after 11:00 if it remains held. |
| B70 | AI is off by default and requires configured provider access. Role restrictions apply when requesting and applying changes. Receipt suggestions are reviewed in the editor before adoption. | An owner can review and discard a proposed receipt change. |

## Open questions and discrepancies

| ID | Status | Finding |
|---|---|---|
| B71 | CONFLICT | Sign-in behavior specifies and implements a 30-second wait after five failures. An accompanying developer comment says two minutes. |
| B72 | CONFLICT | Earlier backup guidance specifies retaining 14 copies. The implemented setting defaults to 30 with an adjustable range. |
| B73 | UNKNOWN | Exact power-cut interruption behavior during sale, hold, recall and automatic draft writes. The Billing, saved cart and backup handling were checked through source inspection. |
| B74 | UNKNOWN | End-to-end responsiveness on the target till with 10,000 products and 50,000 bills. The local data test met its search and bill retrieval thresholds. |
