# Data model

The shop keeps **21 business record collections**. A collection's fields may be required for the stored record even when VetPOS supplies them automatically. Examples are fictional. Dates are written DD/MM/YYYY here. A timestamp records the instant the event occurred. See [Developer Notes](17_DEVELOPER_NOTES.md) for source mapping and storage details.

Every record in the following 21 collections has these four fields.

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Record identifier | Whole number | Yes | 42, assigned by VetPOS |
| Created time | Timestamp | Yes | 02/12/2026 09:30, supplied at creation |
| Updated time | Timestamp | Yes | 02/12/2026 10:15, refreshed on change |
| Created by | User identifier | No | 3, can also be recorded for system activity if an account was active |

## 01. Users

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Username | Text | Yes | n.perera, unique |
| Full name | Text | Yes | Nila Perera |
| Role | Choice | Yes | Cashier or Owner |
| PIN verification data | Protected text | Yes | Used to check a PIN |
| Active | Yes or no | Yes | Yes for an account that can sign in |
| Last sign-in | Timestamp | No | 02/12/2026 08:55 |

## 02. Suppliers

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Hill Pet Supplies |
| Phone | Text | No | 0110000000 |
| Address | Text | No | 42 Example Road |
| Note | Text | No | Deliveries on Wednesday. This stored field has no supplier editing input in the current workflow. |
| Active | Yes or no | Yes | Yes, available in standard supplier choice |

## 03. Categories

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Dog food, unique |
| Sort order | Whole number | Yes | 99 for a newly added category |

## 04. Products

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Name | Text | Yes | Coastal Puppy Food 2 kg |
| Main barcode | Text | No | 2000000000015 |
| Category | Category identifier | Yes | Dog food |
| Unit | Choice | Yes | Piece, Pack, Bag, Kg, Bottle, Box, Tin, Sachet, Tube or Strip. Quantities are whole units. |
| Latest product cost | Money | Yes | Rs 1,350.00, initially entered on product or carried from latest stock entry |
| Product selling price | Money | Yes | Rs 1,790.00, fallback for billing when there are no sellable batches, and the product-level price when adding new stock |
| Reorder level | Whole number | Yes | 5, with 0 disabling the low-stock rule |
| Tracks expiry | Yes or no | Yes | Yes, also set when stock is received or updated with an expiry date |
| Price choice | Choice | Yes | One price, use first eligible stock price, or ask at billing |
| Is medicine | Yes or no | Yes | Yes for a medicine |
| Generic name | Text | No | Ivermectin |
| Strength | Text | No | 1% w/v |
| Dosage form | Text | No | Oral liquid |
| Species | Text | No | Dogs, cats |
| Recorded quantity on hand | Whole number | Yes | 12. Includes expired stock and can become negative when above-stock selling is enabled. Sellable stock is derived separately from eligible batches. |
| Active | Yes or no | Yes | Yes to make available in standard product lookup |

## 05. Additional product barcodes

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Code | Text | Yes | 2000000000022, an alternate code for that product |

One product can have multiple codes. The main code is stored with the product.

## 06. Goods receipts

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Goods receipt number | Text | Yes | GRN-00012, assigned by VetPOS and unique |
| Supplier | Supplier identifier | No | Hill Pet Supplies |
| Supplier invoice number | Text | No | HP-182 |
| Invoice date | Date | Yes | 01/12/2026 |
| Total cost | Money | Yes | Rs 13,500.00, the sum of goods receipt item costs |
| Note | Text | No | December replenishment |

## 07. Goods receipt items

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Goods receipt | Goods receipt identifier | Yes | GRN-00012 |
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Quantity received | Whole number | Yes | 10 |
| Unit cost | Money | Yes | Rs 1,350.00 |
| Unit selling price | Money | Yes | Rs 1,790.00 |
| Batch number | Text | No | CF-26A |
| Expiry date | Date | No | 15/02/2027 |
| Total cost | Money | Yes | Rs 13,500.00, quantity times unit cost |

## 08. Stock batches

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Goods receipt item | Goods receipt item identifier | No | Original delivery item. Opening stock may omit this. |
| Batch number | Text | No | CF-26A |
| Expiry date | Date | No | 15/02/2027 |
| Unit cost | Money | Yes | Rs 1,350.00 |
| Unit selling price | Money | Yes | Rs 1,790.00 |
| Quantity recorded as received | Whole number | Yes | 10. An upward stock correction can increase this value to the new on-hand quantity. |
| Quantity still on hand | Whole number | Yes | 8, bounded by zero and quantity recorded as received |

The batch carries its own price, cost and expiry. The initial values come from a delivery item or opening stock.

## 09. Stock movements

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Product | Product identifier | Yes | Coastal Puppy Food 2 kg |
| Batch | Batch identifier | No | CF-26A, omitted for units sold without a batch |
| Quantity change | Signed whole number | Yes | −2 |
| Product quantity afterward | Signed whole number | Yes | 8 |
| Reason | Choice | Yes | Opening, receipt, sale, sale void or adjustment |
| Reference | Text | No | Bill 1042 or GRN-00012 |
| Note | Text | No | Damaged stock discarded |

These movements preserve stock history.

## 10. Sales

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Bill attempt identifier | Unique identifier | Yes | Carried with the cart so retrying returns the same saved bill |
| Bill number | Whole number | Yes | 1042, distinct from the record identifier |
| Status | Choice | Yes | Completed or Voided |
| Cashier | User identifier | Yes | Nila Perera, name retrieved from the user record |
| Subtotal | Money | Yes | Rs 3,580.00, quantity times charged unit price before discounts |
| Item discount total | Money | Yes | Rs 80.00 |
| Bill discount kind | Choice | No | Percentage or fixed amount in the billing workflow |
| Bill discount entered value | Money or percentage | Yes | 10 for 10%, or 0 when none |
| Bill discount amount | Money | Yes | Rs 350.00 |
| Total | Money | Yes | Rs 3,150.00 |
| Paid | Money | Yes | Rs 3,150.00, the amount the shop keeps |
| Change | Money | Yes | Rs 350.00 |
| Cost total | Money | Yes | Rs 2,700.00, summed from sold items |
| Note | Text | No | Customer: Savi · 0700000000, optionally followed by free-form note |
| Voided time | Timestamp | No | 02/12/2026 10:25 |
| Voided by | User identifier | No | Staff member who performed the void |
| Void reason | Text | No | Changed: replaced by a new bill |

Bill note can include customer name or phone, a free-form note and a reference such as “Replaces bill 1042.” The relationship to a replaced bill and the customer details are only carried by this text. Owner approval is recorded separately in the activity history.

## 11. Sale items

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale | Sale identifier | Yes | Bill 1042 |
| Item order number | Whole number | Yes | 1 |
| Product | Product identifier | Yes | Product 42 |
| Saved product name | Text | Yes | Coastal Puppy Food 2 kg |
| Saved product barcode | Text | No | Main code 2000000000015, even when an alternate code was scanned |
| Quantity sold | Whole number | Yes | 2 |
| Original unit price | Money | Yes | Rs 1,850.00, the bill's original price before change |
| Charged unit price | Money | Yes | Rs 1,790.00 |
| Item discount kind | Choice | No | Per unit, fixed amount or percentage |
| Item discount entered value | Money or percentage | Yes | 40 for Rs 40.00 per unit |
| Item discount amount | Money | Yes | Rs 80.00 |
| Bill discount share | Money | Yes | Rs 350.00 |
| Final item total | Money | Yes | Rs 3,150.00 after both types of discount |
| Item cost total | Money | Yes | Rs 2,700.00 |

The name and main barcode come from the product at checkout. Prices, quantity and discount input come from the cart and resulting totals. Cost comes from the consumed batches, plus the product-level cost for any quantity sold without a batch. These facts are protected after save. Product renames and price changes leave saved item snapshots intact. The account name on an opened bill is looked up live. The sale item keeps batch allocations separately and has no snapshot of expiry dates.

## 12. Sale item batch allocations

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale item | Sale item identifier | Yes | Item 1 of bill 1042 |
| Batch | Stock batch identifier | Yes | Batch CF-26A |
| Quantity used | Whole number | Yes | 2 |
| Saved unit cost | Money | Yes | Rs 1,350.00 |

A sale item may consume more than one batch. Quantity sold without batch stock has no allocation. Void uses these allocations to restore quantities to their original batches.

## 13. Payments

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Sale | Sale identifier | Yes | Bill 1042 |
| Method | Choice | Yes | Cash, Card or Bank transfer |
| Applied amount | Money | Yes | Rs 3,150.00, the amount applied to the sale |
| Tendered amount | Money | Yes | Rs 3,500.00 handed over in cash. It equals the applied amount for other methods. |
| Reference | Text | No | Last four digits or bank reference, for non-cash payment |

A split payment generates multiple payment records as applicable. Cash is combined into one applied entry. An original payment record stays in history after void.

## 14. Held bills

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Label | Text | No | Customer getting another item |
| Cart contents | Saved cart | Yes | Original item quantities, prices and discounts |
| Total | Money | Yes | Rs 3,150.00 at hold time |
| Item count | Whole number | Yes | 2 units, rather than number of distinct products |

Holds retain the common creation time and staff member. A hold is removed when recalled or discarded.

## 15. Draft bills

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| User | User identifier | Yes | Nila Perera. At most one unfinished cart per user. |
| Cart contents | Saved cart | Yes | Contents last saved during Billing |

The cart carried by a hold or draft contains the bill attempt identifier, an ordered list of items and optional bill discount. Each cart item includes product identifier, name, optional barcode, quantity, original and charged unit prices, optional discount kind and value, and optional batch price choice. The saved cart has no customer name, phone, free-form note, replacement bill reference or payment entries.

## 16. Settings

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Settings group | Text | Yes | Billing, unique per group |
| Settings values | Structured values | Yes | Automatic receipt printing enabled |

Groups cover shop, billing, printer, backup, AI, appearance preferences, updates and current receipt design. The current receipt design includes named receipt elements and their contents, delivery conditions, content and disclosure options, and printing preferences. It can refer to shop details, sale and payment data. See [Settings](09_SETTINGS.md) and [Printing and hardware](07_PRINTING_AND_HARDWARE.md) for their use.

## 17. Document counters

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Document kind | Text | Yes | Bill or goods receipt |
| Last assigned number | Whole number | Yes | 1042 for bills, or 12 for GRN-00012 |

## 18. Activity history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Action | Text | Yes | Bill voided |
| Affected record kind | Text | No | Sale |
| Affected record identifier | Whole number | No | Identifier of bill 1042 |
| Previous value | Text | No | Rs 1,850.00 |
| New value | Text | No | Rs 1,790.00 |
| Summary | Text | Yes | Bill 1042: price of Coastal Puppy Food 2 kg changed |
| Approved by | User identifier | No | Owner who approved a void |

## 19. AI history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Question | Text | Yes | What items are low in stock? |
| Tool-use details | Structured list | Yes | Lookup activity for the reply |
| Answer | Text | No | Example generated summary of stock to reorder |
| Provider | Text | No | Groq |
| Model | Text | No | Model configured by the owner |
| Duration | Whole number in milliseconds | Yes | 850 |
| Error | Text | No | Failure detail when recorded |

## 20. Backup history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Backup name | Text | Yes | Automatic copy made on 02/12/2026 |
| Kind | Choice | Yes | Automatic, manual, before restore or before update |
| Amount of data | Whole number in bytes | Yes | 1,048,576 |
| Verified | Yes or no | Yes | Yes when the copy passes its check |
| Error | Text | No | Field exists. The normal completion path records verified copies. |

The history entry and the backup copy are separate. The list of available copies is based on copies still present.

## 21. Receipt design history

| Field | Type | Required | Example or meaning |
|---|---|---|---|
| Summary | Text | Yes | Before save |
| Receipt design snapshot | Structured values | Yes | The contents and preferences of a retained version |

History keeps up to 30 versions of the active receipt design. It does not link to a separate design record or snapshot every separate shop and printer setting.

## Other stored material and derived information

| What | Information | Relationship or lifecycle |
|---|---|---|
| Receipt design recovery | Unsaved receipt design | Stored separately. Restorable when different from the loaded design. |
| Named custom receipt templates | Name and receipt design per template | Stored separately. Built-in templates are provided by VetPOS. |
| Shop branding | Uploaded shop branding and generated shortcut branding | Local assets outside the business record collections. |
| Local backup copies | Point-in-time copies of business records and settings | Separate optional extra destination. The ordinary copy excludes separately stored branding, custom templates and design recovery. |
| Diagnostics | Time, severity, source and message | Rotating operational logs separate from activity and AI history. |
| Exported material | Reports, receipts, receipt designs and support material | Files written by explicit workflows or selected printing mode. No separate business collection holds exported documents. |
| Updates | Downloaded release and readiness markers managed by the updater | Separate from shop business records. |
| Customer display | Optional name and phone from the current bill | Stored only in the note when the sale completes. There is no customer history or account collection. |
| Reports and alerts | Sales, profit, stock, expiry, activity and attention counts | Recomputed from business records. |
| Session and unpaid payment entries | Current account, current sign-in attempt counts and payment entries waiting for confirmation | Kept for the active app session or interaction. |
