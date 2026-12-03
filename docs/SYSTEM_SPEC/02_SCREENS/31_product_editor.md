# New product / product name

- Type: screen
- Purpose: Create or change a product, review its stock, and correct batches as permitted.
- Used by: Owner and Cashier.
- How to reach it: Add product, Ctrl+N, the Add a product search action, select a product, or open a Home low-stock product.
- Where the user goes next: Return to Products by closing, add another product through the keyboard confirmation flow, or open category, barcode and batch actions.
- How often used: daily (workflow estimate).
- Priority for the user: important.

## Information shown

| Item | Meaning | Type / format | Example | Source | When absent |
| --- | --- | --- | --- | --- | --- |
| Name or New product | Identity of the edited product | Text | New product | Product name or creation state | Never |
| Stock on hand | Product stock across batches | Integer units | 8 | Product record | New product |
| Batch entries | Quantity, expiry status and date, price status, received date, selling price, batch identifier | Integer, text, date, Rs | 8 units; Current price; received 01 Dec 2026 | Positive remaining batches, dated batches first by expiry, then receipt | New product or no remaining batch |
| Price policy | Two prices still in stock | Text | “Two prices on hand: old price sells first” | Current product stock pricing policy | Single price policy |
| Medicine details | Generic name, strength, form and applicable animals | Text | Ivermectin; 1% w/v; Injection; Cattle | Medicine information | “This is a medicine” off |

## Things the user can do

| Action | How / shortcut | Result and feedback | Confirmation / permission | Saved or printed |
| --- | --- | --- | --- | --- |
| Save product | Ctrl+S or choose action | Shows “Saved: [name]” or “Saved: [name] with [quantity] in stock” and opens saved product | No prompt from these two entry points / both | Product and optional opening delivery |
| Save through last field | Enter | Opens confirmation and, for a new product, opens the next form after success | Explicit confirmation / both | Same product and opening delivery data |
| Generate | Choose barcode action | Fills primary barcode with the next in-store value | Existing primary barcode requires confirmation / both | The draft gets an unused in-store number. It links to this product on save |
| New category | Choose New beside Category | Opens New category | Both | A successful category save is immediate |
| Remove | Choose Remove for existing product | Opens confirmation | Owner only | Deletes unused product or switches off a product with history |
| Correct a batch | Change expiry date or Change count | Opens the corresponding dialog | Expiry correction for both; count correction owner only | Writes changed batch value and audit history if applicable |
| Close | Esc or Close | Closes editor and clears selection | No discard prompt / both | Unsaved edits do not apply |

## Things the user can enter

| Field | Type / required | Default | Allowed values and validation | Enter |
| --- | --- | --- | --- | --- |
| Name (with pack size) | Text, required | Blank | 120 characters after trimming. “Enter the product name (with the pack size, e.g. "Whiskas Adult 1.2 kg").” “The name is too long (120 letters at most).” A duplicate fails | Next field |
| Barcode | Text, optional | Blank | Primary value max 40 characters; unique across products. “The barcode is too long.” | Next field |
| More barcodes (comma between) | Text list, optional | Blank | Comma-separated; trimmed, deduplicated; unique across products | Next field |
| Category | Existing category, required | Previous editor category or first available | “Choose a category.” | Field navigation |
| Unit | Choice, required | Piece; can carry over from an unsaved new product | Piece, Pack, Bag, Kg, Bottle, Box, Tin, Sachet, Tube, Strip | Field navigation |
| Reorder level | Whole number, required | 0 | “The reorder level is a whole number (0 = no warning).” | Next field |
| Cost price (Rs); Selling price (Rs) | Money, required | 0 and 0 | Nonnegative with up to two decimal places and no more than Rs 100,000,000 each. “Type the prices like 450 or 450.50.” | Next field |
| How many; Expiry date | Whole number; date, both optional for new product | Empty | A date requires positive opening stock. Already-passed dates are rejected. Blank date means no expiry for this delivery | Field navigation |
| This is a medicine; medicine details | Choice and optional text | Off, except carry-over from an unsaved new product | Generic name 120 characters, strength 60, form 60, animals 120; extra characters are cut off on save. Suggested forms include Tablet, Chewable tablet, Capsule, Injection, Oral liquid, Oral powder, Spot-on, Spray, Ointment / cream, Shampoo, Drops, Vaccine, Bolus and Premix (feed) | Field navigation |
| For sale (switch off to hide it from billing) | Choice | On | On or off | Enter on last applicable field triggers save confirmation |

## States

Existing products without batches show “No stock yet. Add it in Stock in (Ctrl+2).” Validation messages include “Stock now is a whole number, like 12.”, “This expiry date has already passed. Pick the date printed on the pack.”, “Type how many you have now, so the expiry date is saved with them.”, “That barcode is already used by "[product]".” and “A product called "[name]" already exists.” Missing products return “That product no longer exists.” Offline editing uses shop records. A Cashier can choose Remove but sees “Only the owner can remove products.” Batch count is unavailable to Cashiers. Stock actions only apply to batches with positive remaining units.

## Keyboard

New product requests focus in Name. Ctrl+S saves. Esc closes the editor. Enter advances through editor fields and the intended last-field flow asks to save. Generate is skipped by Tab. A scanner can type its value into Barcode; its Enter suffix can advance the form.

## Rules touched

A new product with opening stock produces both a product and a delivery. For example, 8 units at Rs 100 cost records Rs 800 in opening stock. Stock and expiry are maintained per batch. See [Business rules](../05_BUSINESS_RULES.md).

## Edge cases

1. An expiry entered with zero opening stock is rejected.
2. An existing active product blocks the same name. An existing barcode blocks reuse across products even if a product is switched off.
3. A product can be saved without a barcode and later given one in Labels.
4. Zero-remaining batches do not appear, including an adjusted batch reduced to zero.
5. Opening stock is saved after the product itself. If the stock save fails, the product can already exist while the editor reports an error.
6. Expiry details for existing stock are changed per batch instead of using the optional opening expiry.
7. Changing the catalogue selling price on this form does not rewrite the stored prices of existing batches.

## Open questions

UNKNOWN: Actual focus and last-field Enter sequence with every conditional medicine and expiry field has not been exercised on Windows.
