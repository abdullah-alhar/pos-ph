# Screen briefs

## VetPOS startup

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Report startup progress until first setup or sign-in is ready.
- **Must show** “Starting services…” then “Opening database…” then “Preparing sign-in…”
- **Must allow** Wait for Set up your shop or Sign in. Startup errors lead to recovery or support.
- **States to cover** New data opens first setup. Existing accounts lead to Sign in. Offline startup is supported.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Set up your shop

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** First owner during initialization.
- **Goal** Create the shop identity and first owner account.
- **Must show** “The shop” and “The owner’s account” describe the two groups of inputs.
- **Must allow** Use “Create and start”. Successful setup creates an account, saves the shop name, optionally seeds data in an empty catalogue, then opens Home.
- **States to cover** Errors include “Enter the shop’s name.” (source uses a straight apostrophe), “Enter your name.”, “A PIN is 4 to 8 digits.” and “The two PINs are not the same.” Offline setup uses local data.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Sign in

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Active Owner and Cashier accounts.
- **Goal** Identify the user and open the till with that user’s permissions.
- **Must show** Active accounts show person name and role when there are up to eight. The most recently signed-in account is suggested when there is no matching prior user.
- **Must allow** Choose an account or type its username, enter the PIN, and submit. Success opens Home.
- **States to cover** Invalid attempts show remaining tries. Five failed attempts lock that username for 30 seconds. Disabled account can produce “This account is switched off. Ask the owner.” Offline sign-in uses local accounts.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Lock screen

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Current signed-in Owner or Cashier.
- **Goal** Suspend access while preserving the current till session.
- **Must show** Current person’s name, PIN prompt and attempt feedback.
- **Must allow** Enter the current user’s PIN to resume. “Sign in as someone else” tries to save the current user’s draft, ends that session, then opens Sign in.
- **States to cover** Wrong PIN reports tries remaining. Five failures cause a 30-second wait. Switching accounts stays available. No network is needed.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Home

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier; destinations follow role visibility.
- **Goal** See today’s shop position and reach work that needs attention.
- **Must show** Shop-local weekday and DD/MM/YYYY date; “Sales today” in Rs, “Bills today” count and “Low stock” count.
- **Must allow** “New sale” or “Start a sale” opens Billing. Choose a work destination. Choose low stock to open product details or expiry to open Reports. Choose a held bill to recall it. Choose a recent bill to go to Bills & receipts with its number as search.
- **States to cover** Loading can show a dash before values arrive. “Stock levels and expiry dates look healthy.” applies when no such entries are listed. “No bills yet. Start a sale.” is available for an empty bill list. Errors can offer Retry.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Search

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier, with role-filtered actions.
- **Goal** Find destinations and common actions by typing words.
- **Must show** Each result shows a title, category and shortcut if defined. Results follow registered order.
- **Must allow** Run a result to open the relevant destination or action. Owner-only results include Backup now, Profit report and Activity log.
- **States to cover** Starts with available commands and first selected. A query with no matches leaves no selected action. Offline access depends on selected action.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Keyboard shortcuts

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Look up common keyboard commands.
- **Must show** Command groups contain shortcut and action description, including billing, payment and general navigation.
- **Must allow** Read the reference and choose “Close” to return to current work.
- **States to cover** Runs offline. Help content is shared across both roles.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Notifications

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier; some notices are owner-only.
- **Goal** Find shop conditions requiring action.
- **Must show** Out-of-stock and low-stock groups, bills held over two hours, and for owners last verified backup status and today’s price changes, discounts or voids.
- **Must allow** Choose stock notice for low stock products, held notice for recall, backup for Settings or changes for Reports. “Close” leaves current work in place.
- **States to cover** “All clear” and “Nothing needs attention: stock and backups are fine.” when there are no notices. Failed refresh is recorded internally.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Signed-in account

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Find staff identity, PIN management and shift controls.
- **Must show** Full name and @username.
- **Must allow** Choose Change my PIN, Keyboard shortcuts, Lock screen or Log out. Log out attempts to save current draft and returns to Sign in.
- **States to cover** Available while signed in, including offline.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Billing

- **Screen** Billing
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Make, hold, correct, or complete a sale.
- **Must show** Amount due and Current bill, # / Item / Price / Qty / Total, Subtotal / Item discounts / Bill discount, Held, Edit or return progress, Bill saved.
- **Must allow** Scan or search (F2 / Enter); Pay (F12); Qty / adjust quantity (F3 / + / −); Price (F4); Discount (F5 / F6); Remove (Delete); Hold / Held / New (F8 / F9 / Ctrl+H / Ctrl+N); Past bills / Reprint / Open last bill (F7 / F10 / Ctrl+L); Edit last bill (Ctrl+E); Add customer / Check product price (Ctrl+K / Ctrl+P); Open cash drawer / Lock screen / Clear bill (Ctrl+D / Ctrl+Shift+L / Ctrl+Delete); Pick batch (Ctrl+B); All keys / Ask AI (F1 / Ctrl+J).
- **States to cover** Empty state says “Scan a barcode or type a product name”. Loading product results runs locally. An unmatched value says “Nothing found for ‘{value}’. Check the name or scan again.” A changed discount or stock count may produce a warning. After save, “Scan the next item to start a new bill” and “Print again” are available. First use for the session can offer draft recovery. Payment and local printing work offline. Bills exceeding 300 entries are rejected at checkout.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Product suggestions

- **Screen** Product suggestions
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Find and add an active product without needing its full barcode.
- **Must show** Results and Result count, Availability.
- **Must allow** Add to bill (Enter); Choose (↑ / ↓); Close (Esc).
- **States to cover** Search waits 140 ms after typing and stops outdated requests. Suggestions disappear for a new query or when leaving Billing. No matches are confirmed on submission. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Billing actions menu

- **Screen** Billing actions menu
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Reach sale-history, customer, product-price, drawer, lock and clear actions.
- **Must show** Available actions and the current state.
- **Must allow** Past bills (F7); Edit last bill (Ctrl+E); Reprint last bill (F10); Add customer (Ctrl+K); Check product price (Ctrl+P); Open cash drawer (Ctrl+D); Lock screen (Ctrl+Shift+L); Clear bill (Ctrl+Delete).
- **States to cover** Available during Billing whether or not the bill has items. Restricted actions are disabled here. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Bill item actions menu

- **Screen** Bill item actions menu
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Change or remove one selected sale item.
- **Must show** Selected item actions and the current state.
- **Must allow** Change quantity (F3); Change price (F4); Item discount (F5); Remove item (Delete).
- **States to cover** Menu applies only when an item is selected. Owner-only pricing is disabled for cashiers. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Take payment

- **Screen** Take payment
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Record cash or electronic payments and finish the current sale.
- **Must show** Total to pay and Subtotal / Item discounts / Bill discount, Paid by, Payment entries, Still to pay / Change, Cash choices.
- **Must allow** Pay and print (Enter); Pay remainder as cash (F12); Choose Cash, Card or Bank transfer (C / K / B); Apply, choose or remove bill discount (Enter in Discount field); Back to bill (Esc); Remove part payment.
- **States to cover** If cash is short, the system tells the user what remains. Empty first payment can settle the exact amount. Empty after a part payment gives “Still to pay {amount}. Type the amount received, or press F12 to take the rest in cash.” Cash overpayment gives change. Card and bank cannot exceed the bill. Offline payment recording is supported.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Past bills

- **Screen** Past bills
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Find an old bill, inspect the saved details, print it again or request correction or return.
- **Must show** Matches and Bill detail, Items and totals, Dates.
- **Must allow** Reprint (Enter); Edit bill (F2); Return items (F4); Search and inspect (↑ / ↓).
- **States to cover** No results gives “No bills match "{query}".” or “No bills for these days.” Errors use app-wide handling. A voided bill cannot be edited or returned here. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Restore the unfinished bill?

- **Screen** Restore the unfinished bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Recover a draft after the app closes or power goes off.
- **Must show** Draft summary and the current state.
- **Must allow** Restore bill (Enter); Start new; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is omitted when no saved draft exists. Esc declines the recovery and therefore also clears the saved draft.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Which price? — {product}

- **Screen** Which price? — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Select a selling price for an item stocked at more than one price.
- **Must show** Price choices and Explanation.
- **Must allow** Add at this price (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If only one price is available, there is no question. Stock validation continues after selection.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Quantity — {product}

- **Screen** Quantity — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Change the number of units for a selected item.
- **Must show** Item and current quantity and the current state.
- **Must allow** Set quantity (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The dialog requires a selected item. Successful change recalculates totals. An unavailable amount reports stock status.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Price — {product}

- **Screen** Price — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal of the screen** Override the selected item price on the current bill.
- **Must show** Shelf price and the current state.
- **Must allow** Change price (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. A cashier invoking the shortcut sees “Changing prices needs owner permission.” A changed item price may show a confirmation message.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Discount — {product}

- **Screen** Discount — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Set, preview or remove a discount.
- **Must show** Gross for selected item and Discount type, Preview.
- **Must allow** Apply (Enter); Remove discount; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. Rs 10.00 off each of 2 units is Rs 20.00 off.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Bill discount

- **Screen** Bill discount
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Set, preview or remove a discount.
- **Must show** Bill after item discounts and Discount type, Preview.
- **Must allow** Apply (Enter); Remove discount; Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The preview shows the error until the value is valid. 5% of Rs 980.00 is Rs 49.00.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Remove this item?

- **Screen** Remove this item?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm removal of one selected sale item.
- **Must show** Item and the current state.
- **Must allow** Remove (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. The question is skipped when confirmation is disabled.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Start a new bill?

- **Screen** Start a new bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Decide whether to hold the current items before starting a new bill.
- **Must show** Bill message and the current state.
- **Must allow** Continue (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If there are no items, New opens a clean bill immediately. Held success says “Previous bill put on hold.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Clear the current bill?

- **Screen** Clear the current bill?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm discarding all current bill entries.
- **Must show** Item count and the current state.
- **Must allow** Clear bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. An empty sale instead says “The bill is already empty.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Hold this bill

- **Screen** Hold this bill
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Save the current bill temporarily for recall.
- **Must show** Recall guidance and the current state.
- **Must allow** Hold bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Success says “Bill held. Press F9 to bring it back.” Empty current sale says “There is nothing to hold.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Held bills

- **Screen** Held bills
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Restore a bill saved temporarily by a cashier.
- **Must show** Held bills and the current state.
- **Must allow** Recall bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “There are no held bills.” appears instead when empty. A nonempty cart must be cleared, paid or held first.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Last bill #{number}

- **Screen** Last bill #{number}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Inspect the latest saved bill of the signed-in user and reprint it.
- **Must show** Bill identity and Items, Total / Paid / Change, Note.
- **Must allow** Reprint (COPY) (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If none, “There is no saved bill yet.” If data disappeared, “That bill could not be found.” Voided bills are labeled “VOIDED”.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Add customer

- **Screen** Add customer
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Associate optional customer details with the current bill.
- **Must show** Guidance and the current state.
- **Must allow** Save (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. “Customer set: {name or phone}” follows a save with details. “Customer cleared.” follows clearing both fields.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Check product price

- **Screen** Check product price
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Look up a price and stock without adding the item to the bill.
- **Must show** Guidance and the current state.
- **Must allow** Look up (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Unknown input says “No product found for "{query}".”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Price lookup

- **Screen** Price lookup
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Read a product’s current selling price and available unit count.
- **Must show** Matches and the current state.
- **Must allow** OK / Close (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only shown when matches exist. Available offline.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Pick batch — {product}

- **Screen** Pick batch — {product}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Choose the batch price group for a selected item.
- **Must show** Choices and the current state.
- **Must allow** Use batch (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. No batches gives “No batches available for this item.” No sellable ones gives “No sellable batches on hand.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Finish this bill first

- **Screen** Finish this bill first
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Protect active items when an old bill is requested for change or return.
- **Must show** Reason and the current state.
- **Must allow** OK (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Skipped when there are no current items.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Change bill {number}?

- **Screen** Change bill {number}?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Confirm cancellation and replacement of a paid bill.
- **Must show** Original bill and the current state.
- **Must allow** Edit bill (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Return items from bill {number}?

- **Screen** Return items from bill {number}?
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Open a paid bill as an adjusted sale for an item return.
- **Must show** Original bill and the current state.
- **Must allow** Open for return (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Voided and missing sales are blocked before this confirmation. The user continues in Billing after approval.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Owner approval

- **Screen** Owner approval
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Cashier with approval from an active owner.
- **Goal of the screen** Authorize a cashier to change or reopen a paid sale.
- **Must show** Reason and the current state.
- **Must allow** Approve (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Only displayed when the signed-in user is not an owner. Cancel leaves the original bill untouched.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Add note to bill

- **Screen** Add note to bill
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Enter optional information that can be printed with the sale.
- **Must show** Current note and the current state.
- **Must allow** Save note (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. Defined success text is “Bill note saved.” or “Bill note removed.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## {Product name}

- **Screen** {Product name}
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Inspect a selected product and its batch details.
- **Must show** Stock summary and Batches.
- **Must allow** Close / Done (Enter); Cancel (Esc).
- **States to cover** Available offline. A signed-in cashier or owner must first enter Billing. Cancel closes the dialog and leaves the previous workflow available. If missing, “Product details not found.” With no batch records, “No batch records on hand.”
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Sale receipt

- **Screen** Sale receipt
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Provide evidence of a completed or voided sale and its return of change.
- **Must show** Sale and totals and Sale items, Payments and change, Shop information, Sale context, Copy or void status.
- **Must allow** Automatic print; Reprint (F10); Test print.
- **States to cover** Saved sales can print locally. Printer settings offer 58 mm and 80 mm paper. The printer may be absent, unresponsive or configured to save a text proof. An automatic print can be silently skipped if printing is off or no printer is selected.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Bill draft autosave

- **Screen** Bill draft autosave
- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner or cashier.
- **Goal of the screen** Keep the current unpaid cart recoverable for the signed-in user.
- **Must show** Recovery data and the current state.
- **Must allow** Recover.
- **States to cover** Save is queued 400 ms after the most recent bill recalculation. Empty cart removes the draft. Periodic save errors are logged. The background process itself has no direct user interaction.
- **Constraints** Preserve keyboard operation, local workflows and any permissions described here.
- **Not decided** Visual choices remain open.

## Products

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Find, review and maintain products and stock status.
- **Must show** Product, barcode, selling price, available units, category, status and low-stock count.
- **Must allow** Find and open products, use stock filters, start a new product (Ctrl+N), and open the AI assistant when available.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## New product / product name

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create or change a product, review its stock, and correct batches as permitted.
- **Must show** Product fields, stock quantities and batch receipt, price and expiry details.
- **Must allow** Save (Ctrl+S), cancel (Esc), maintain categories and barcodes, and use stock corrections according to role.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Add this product? / Save the changes?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Confirm the product name and selling price before saving through the Enter workflow.
- **Must show** Name and proposed selling price.
- **Must allow** Confirm with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Replace the barcode?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Confirm replacing an existing primary barcode in the current product draft.
- **Must show** Existing barcode and replacement question.
- **Must allow** Generate a replacement with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## New category

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create and select a category for the current product.
- **Must show** Category name and validation.
- **Must allow** Add with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Remove [product name]?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal** Review the effect of removing a product before confirming.
- **Must show** Product name and consequences for stock and bill history.
- **Must allow** Remove with Enter after review or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Change expiry date

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Correct the expiry date of one batch or clear it for stock that does not expire.
- **Must show** Selected batch context and its existing expiry date.
- **Must allow** Correct or clear expiry and save with Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Change stock of this batch

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner.
- **Goal** Correct a batch count and record why stock changed.
- **Must show** Batch, receipt date and quantity before correction.
- **Must allow** Enter a signed adjustment and reason, save with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Stock in

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Record incoming products, quantities, prices and batch expiry as one delivery.
- **Must show** Draft items and batches, supplier and invoice, total units and cost, warnings, and recent deliveries.
- **Must allow** Search or scan, enter a delivery, create suppliers, create batches with expiry, and save with Ctrl+S.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Stock in product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Stock in.
- **Must show** Matching product names and units on hand.
- **Must allow** Choose a matching product for Stock in with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## New supplier

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Create an active supplier for this and later deliveries.
- **Must show** Name, phone, address and any validation message.
- **Must allow** Add supplier with Enter or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## New price for [product name]

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Set how the current and incoming stock will price at billing.
- **Must show** Product, existing sellable units, current prices and proposed price.
- **Must allow** Choose one of the three policies using Up/Down, accept with Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Labels

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Prepare shelf and product labels and send them to a selected printer.
- **Must show** Products, barcode, current label price, copy count, paper choice, options and the print preview.
- **Must allow** Scan or search, set copies, assign missing barcodes, and print with Ctrl+P.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Labels product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Labels.
- **Must show** Matching product names and current catalogue price.
- **Must allow** Choose a matching product for Labels with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Print labels — choose printer

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose the printer and submit the prepared label job.
- **Must show** Available printer choices and applicable preferences.
- **Must allow** Choose a printer, submit the job, or cancel.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## VetPOS labels

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Produce label copies for stock and scanning.
- **Must show** Enabled shop name, product name, price and barcode with the selected media.
- **Must allow** Use each printed sticker for its correct product and barcode.
- **States to cover** Empty content, optional values, multiple pages and print or file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Reports

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Review sales, stock, changes and saved bills, and export current report data.
- **Must show** Current-period totals, product and period breakdowns, stock and expiry, changes, and searchable bill history.
- **Must allow** Choose and filter reports, use product search with Enter, open bills, reprint, request a void, and export.
- **States to cover** Loading where implemented, empty, errors, permissions, and long lists.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Report product matches

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose a matching product for Reports.
- **Must show** Matching product names and stock quantity.
- **Must allow** Choose a matching product for Reports with the keyboard or pointer.
- **States to cover** No matches, one match, multiple matches and keyboard selection.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Void bill #[number]?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Record a reason for undoing a completed bill and warn that money must be returned to the customer.
- **Must show** Bill number, amount and effect on stock and refund.
- **Must allow** Enter a reason, continue with Enter and obtain Owner approval when required, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Owner approval — void bill

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Cashier initiates; an Owner authorizes.
- **Goal** Authorize a Cashier's bill void using an Owner PIN.
- **Must show** Void approval purpose and secret PIN entry.
- **Must allow** Approve with Owner PIN and Enter, or cancel with Esc.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Reports — save exported report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Choose the filename and destination for a report export.
- **Must show** Report filename, folder and file type.
- **Must allow** Save the active report locally or cancel.
- **States to cover** Initial values, invalid input, errors, permissions, cancel and success.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Export PDF — report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Save an A4 printable copy of the chosen report.
- **Must show** Shop, date range, permitted summary and current report data.
- **Must allow** Open or share the saved report with appropriate access.
- **States to cover** Empty content, optional values, multiple pages and print or file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Export Excel — report

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owner and Cashier.
- **Goal** Save the selected report in a spreadsheet for further review.
- **Must show** Shop, date range, permitted summary and current report data.
- **Must allow** Open or share the saved report with appropriate access.
- **States to cover** Empty content, optional values, many records and file errors.
- **Constraints** keyboard operation and limited laptop display area.
- Visual choices are open.

## Bill editor

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Maintain the receipt design and verify what customers will receive.
- **Must show** Current design; Receipt preview; Check; Recovery; Design with AI
- **Must allow** Save (Ctrl+S or Save); Edit receipt components (Add, select, move, duplicate, lock, rename, change printing conditions, exclude/include or remove); Undo or redo (Ctrl+Z or Ctrl+Y); Choose template or Reset Classic (Template selection or Reset Classic); Restore a version or draft (Versions or Restore unsaved changes); Save as template, Import or Export (Named actions); Preview or test print (My latest bill, Printer view, Test print); Save paper (Named action); Choose or remove shop logo (Choose picture or Remove)
- **States to cover** Starts with saved design or Classic on first use. Empty or damaged saved content offers Restore default design, Add items and Add total. Warnings and tips may offer one-step fixes. Offline manual editing works; the connected assistant can fail independently. Invalid required components block Save and Test print.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Design with AI

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Describe a receipt change and review it before using it.
- **Must show** Request and reply history; Proposal; Sample requests
- **Must allow** Ask (Enter or send action; choose an example); Apply (Apply); Discard (Discard)
- **States to cover** May show ready, busy, disabled, network/service error, invalid proposal or preview available. Manual editing and checkout remain available if the service fails.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Reset to Classic?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm replacing the working receipt with the built-in design.
- **Must show** Explanation
- **Must allow** Reset to Classic (Confirm); Cancel (Cancel)
- **States to cover** Confirmation available offline. No changes have been saved at confirmation time.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Use the selected design?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm using a named receipt template.
- **Must show** Template name
- **Must allow** Use design (Confirm); Cancel (Cancel)
- **States to cover** Available offline. A missing custom template cannot be loaded.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Save design as template

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Save a reusable copy of a valid receipt design.
- **Must show** Instruction
- **Must allow** Save template (Confirm); Cancel (Cancel)
- **States to cover** An invalid working design fails before opening the dialog. Save failure produces “Could not save template: {reason}”.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Import receipt design

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a file containing a receipt design.
- **Must show** File picker
- **Must allow** Open (Choose one file); Cancel (Cancel)
- **States to cover** Unavailable files or unusable content can produce “That file is not a valid receipt design.” An imported invalid design may produce “Imported with warning: {reason}”.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Export receipt design

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a location for a copy of the working design.
- **Must show** Destination file
- **Must allow** Save (Choose destination); Cancel (Cancel)
- **States to cover** Export works offline. The export path does not run the normal Save validation first.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Saved receipt versions

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Pick a past receipt design to restore into the editor.
- **Must show** Version choices
- **Must allow** Select version (Choose a listed version); Cancel (Cancel)
- **States to cover** If there are no saved versions the app reports “No saved versions yet. Versions are saved automatically when you save or apply changes.” without opening the choices.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Choose the shop logo

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Choose a picture that identifies the shop on receipts and in the app.
- **Must show** File choices
- **Must allow** Open (Choose an existing picture); Cancel (Cancel)
- **States to cover** After saving, either entry point can report “The logo was saved but could not be shown.”
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## AI Assistant

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Signed-in owners and cashiers. Owner-only actions require an owner.
- **Goal** Ask questions about the shop and request eligible changes to review.
- **Must show** Conversation; Suggested questions; Read sources and destinations; Proposed changes; Service and speech status
- **Must allow** Ask or choose a suggestion (Enter or Ask); Confirm or Cancel (Named action on a proposal); Confirm all changes (Named action with multiple pending proposals); New chat or Stop (Named action); Speak or Read answer (Named action); Open a destination (Choose a linked action)
- **States to cover** Empty conversation offers “Start a conversation”. While awaiting response shows “Thinking…” and Stop. If unavailable, shows the reason. Owner can go to AI settings from an eligible error; cashier can ask the owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## AI Assistant (current work)

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Signed-in owners and cashiers. Owner-only actions require an owner.
- **Goal** Ask about the work already open without navigating away first.
- **Must show** Active work context; Conversation and proposals; Readiness and speech status
- **Must allow** Ask (Enter or send); Confirm changes or Cancel (Proposal’s named action); Close (Escape or Ctrl+J; Close action or double-click outside the Assistant); New chat (Named action); Speak or Read answer (Named action)
- **States to cover** Empty conversation gives example questions. Missing key, AI switched off or service failure is reported separately from the active work. Closing stops speech; it does not itself clear chat.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Settings

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Manage the shop, tills, accounts and optional services.
- **Must show** Shop & logo; Billing; Receipt printer; Users; Backups; AI assistant; Appearance; About, updates & uninstall
- **Must allow** Save settings (Save in the applicable section); Open or remove logo (Choose picture… or Remove logo); Test print or Open cash drawer (Named action); Add user or Change (Named action for an account); Backup now or Restore (Named action; Restore from another file… for unlisted file); Test AI or open provider instructions (Test AI or Open); Open data or logs, save support package (Named actions under About); Check now or Uninstall VetPOS… (Named actions under About)
- **States to cover** Shows saved configuration. Selected changes may report success or a plain-language validation message. Cashiers cannot open Settings via signed-in navigation. Local configuration and backups are available offline; connected AI and online update checks can fail separately.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Add a user

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Create a cashier or owner account.
- **Must show** Instruction; Role help
- **Must allow** Add user (Confirm); Cancel (Cancel)
- **States to cover** Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Change {full name}

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Change an existing account, its permissions or its sign-in access.
- **Must show** Instruction; Role help
- **Must allow** Save (Confirm); Cancel (Cancel)
- **States to cover** Validation stays in the dialog, including duplicate usernames and attempts to disable the last active owner.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Choose a folder for a second copy (e.g. a USB drive)

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Select an optional second backup destination.
- **Must show** Folder chooser
- **Must allow** Select folder (Confirm); Cancel (Cancel)
- **States to cover** Local chooser is available offline. An empty second destination can be saved.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Choose a backup to restore

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Select a backup file that is not in the displayed list.
- **Must show** File picker
- **Must allow** Open (Select a backup file); Cancel (Cancel)
- **States to cover** Available locally. File validity is checked by the restore operation.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Restore this backup?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm replacing current shop data with a backup.
- **Must show** Backup name and consequence
- **Must allow** Restore (Confirm); Cancel (Cancel)
- **States to cover** Restore works locally. Failed verification or failed replacement reports an error; success prompts restart.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Data restored

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Tell the owner that restored data will be loaded after restart.
- **Must show** Completion
- **Must allow** Acknowledge (Dismiss completion)
- **States to cover** Reached only on successful data replacement.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Uninstall VetPOS?

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners. Cashiers have no navigation access.
- **Goal** Confirm removing the app and optionally removing its shop data.
- **Must show** Consequence; Data choice
- **Must allow** Uninstall (Confirm); Cancel (Cancel)
- **States to cover** Portable copy sends the user to the system’s app list and reports that it was not installed with Setup. Unexpected files in the data folder prevent automatic deletion and a copy is kept in Documents.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Receipt draft autosave

- **Product** VetPOS, point-of-sale for vet pharmacies and pet shops.
- **User** Owners initiate the underlying edits. No direct cashier action.
- **Goal** Preserve eligible unfinished receipt designs for recovery.
- **Must show** Recovery status
- **Must allow** Autosave (Automatic every 10 seconds while eligible); Restore unsaved changes (Bill editor action); Discard (Bill editor recovery action)
- **States to cover** Draft timer is started by the editor. Manual Save clears the draft. File access failures during autosave are ignored in the workflow.
- **Constraints** Keyboard access, limited laptop display area, and barcode scanner compatibility at checkout.
- **Visual choices** Open for the designer.

## Change my PIN

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Current Owner or Cashier.
- **Goal** Change the current staff member’s PIN.
- **Must show** “Your PIN is 4 to 8 digits. Nobody else can see it.”
- **Must allow** “Change PIN” validates and saves the new PIN. A successful submission shows “Your PIN is changed.”
- **States to cover** Different new PINs: “The new PINs are not the same.” Wrong current PIN: “Your current PIN is not right.” Invalid new PIN: “A PIN is 4 to 8 digits.”
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Update ready

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Signed-in Owner and Cashier.
- **Goal** Let the user restart at a safe point after an update is ready.
- **Must show** “Update ready. Restart when you finish work.” Version is available in additional help text.
- **Must allow** “Later” dismisses the prompt; it can install on exit. “Restart now” saves the current billing draft and creates a backup before applying the update and reopening.
- **States to cover** The reminder is absent before a version is ready and after dismissal. “The update installs by itself the next time VetPOS closes.” is shown after Later.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Unsupported system

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Explain why VetPOS cannot start.
- **Must show** “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.”
- **Must allow** Acknowledge the notice. The application exits.
- **States to cover** A supported machine proceeds to normal startup.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Data folder unavailable

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening VetPOS.
- **Goal** Tell the user why startup stopped before opening shop data.
- **Must show** “VetPOS cannot create its data folder.” followed by system details.
- **Must allow** Acknowledge. VetPOS exits.
- **States to cover** The system details depend on the failing operation.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Damaged shop data recovery

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone opening this copy before sign-in.
- **Goal** Offer startup recovery using the most recent backup file by write time.
- **Must show** “The shop’s database file is damaged, so VetPOS cannot open it safely.” Restore offer gives backup timestamp and support reference.
- **Must allow** Yes moves damaged data aside, copies the chosen backup and tries to restart. No leads to support instructions. No backup leads directly to support instructions.
- **States to cover** Automatic restoration can fail and leave a support reference. The known damaged files are retained under a different name if moved successfully.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Damaged data support message

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone affected at start.
- **Goal** Give the operator a support reference and available backup location.
- **Must show** Paths and reference vary. Failures can say “The backup could not be restored automatically. Call support with this number: {reference}”.
- **Must allow** Acknowledge. VetPOS exits.
- **States to cover** No sales open in this state.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Startup error

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone affected at start.
- **Goal** Explain the failure and provide a reference for support.
- **Must show** “VetPOS could not start.” followed by recovery instructions or error details.
- **Must allow** Close the app. When offered, copy details or open the logs folder.
- **States to cover** If the normal loading surface is unavailable, a system message is used.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Application error

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Anyone using the affected operation.
- **Goal** Explain problems during a session.
- **Must show** Business errors use specific wording. Known failures can include a reference; unexpected errors can say “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.”
- **Must allow** Correct the stated problem, retry, or note the support reference. Acknowledge the fallback system message if shown.
- **States to cover** AI connectivity problems use warnings. Background task failures may only be logged.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Automatic backup

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Runs for the shop; owners manage configuration.
- **Goal** Keep a recent verified copy of shop records.
- **Must show** Backup details and time are available to owners in Settings. An overdue verified backup can appear under Notifications.
- **Must allow** Owner can make a manual backup, configure an extra destination or restore a selected copy.
- **States to cover** First check after 20 seconds, then hourly. The scheduler waits if an automatic backup is recent. Internal failure logging may be the immediate result.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Automatic updates

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Runs for signed-in shop users; Settings are owner-only.
- **Goal** Check for an available version and prepare it without interrupting an active till.
- **Must show** A prepared version shows “Update ready. Restart when you finish work.” Manual checks show progress and errors.
- **Must allow** The user can restart when work is done or choose Later. The owner can check manually or cancel a manual check.
- **States to cover** About 10 seconds after sign-in if eligible, then every two hours. Automatic activity stops when the till becomes busy; next eligible retry is scheduled.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Session maintenance

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner and Cashier while signed in.
- **Goal** Save unfinished work, refresh shop notices and lock an idle session.
- **Must show** Draft restore offer on Billing, updated notices, or Lock screen when eligible.
- **Must allow** Restore or discard a stored draft. Follow notices. Unlock or switch user after idle lock.
- **States to cover** Draft changes wait 400 ms before saving. Notices first refresh after 30 seconds then every three minutes. Idle is checked every 30 seconds.
- **Constraints** Keyboard-first where interactive. Visual choices are open.

## Test receipt

- **Product** VetPOS, point of sale for vet pharmacies and pet shops.
- **User** Owner validating the setup.
- **Goal** Check a receipt before customer use.
- **Must show** Sample items, amounts, tender and applicable receipt marks.
- **Must allow** Send a test, correct the setup and try again.
- **States to cover** Device ready, missing printer, invalid design, output written locally, print failure.
- **Constraints** Keyboard access; supported paper; visual choices open.
