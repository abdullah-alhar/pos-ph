# User flows

**Windows walkthrough status: Not run for each flow below.** Steps describe the current implementation. Example amounts are synthetic.

## Start of day
1. Open VetPOS. Existing shops reach Sign in. A new shop reaches Set up your shop.
2. Select or type the username and enter the PIN. Home opens.
3. Press Ctrl+1. Restore the current user’s unfinished bill if offered, or start new.

## Normal sale
1. In Billing, scan with Enter or type a product name and choose the match. Eligible products are added.
2. Adjust quantity and check total. An eligible repeat scan normally increases quantity.
3. Press F12 and complete payment. The till saves sale and stock changes and sends a receipt when configured.

## Sale with discount
1. Press F5 for a selected item or F6 for the bill. Choose the discount type and value.
2. Confirm. The till validates and recalculates. A 10% discount on Rs 1,250 saves Rs 125.
3. Review total and pay. Payment can also apply a bill discount.

## Sale with customer details
1. Use Ctrl+K in Billing to enter customer name and phone as applicable.
2. Pay. The details become part of the saved bill note. The dedicated receipt customer field says Walk-in.

## Medicine with batches and expiry
1. Scan the medicine and select the selling-price group if prompted. Ctrl+B can choose from groups for a selected bill item.
2. Pay. Stock with an expired date is excluded. Within the selected price group, the first-expiring eligible stock is allocated.

## Hold and recall
1. Press F8 and optionally name the held bill. Confirm to store the cart and clear its item list.
2. Press F9 or Ctrl+H and select it. Confirm replacement of an active cart if asked. Recall removes the held record.

## Pay cash and give change
1. Open payment with F12 and enter Rs 2,000 for a Rs 1,750 bill.
2. Complete. Give the Rs 250 change shown. F12 inside payment finishes with exact cash for the remaining amount.

## Split, debit/credit or bank transfer
1. Enter and accept the first amount, such as Rs 500 cash of Rs 1,500 due.
2. Choose debit/credit or bank, enter Rs 1,000 and an optional reference where available.
3. Complete once the total is covered. The till records payment, while authorization occurs separately with the bank or device.

## Return or refund
1. Press F7 for Past bills. Choose a paid bill and Return items or F4. Enter a reason and owner PIN when requested.
2. Confirm. The original is voided and stock reversed immediately.
3. Remove returned items from the proposed replacement and collect its new total as applicable. There is no separate refund tender or automatic difference payment.

## Edit an old bill
1. Find it in Past bills, or use Ctrl+E for the owner’s latest own bill. Select Edit bill or F2 in Past bills.
2. Give a reason and approve if prompted. Confirm voiding the original.
3. Change the replacement cart and pay. It gets a new number. An original bill reference can appear in the note.

## Reprint a bill
1. Press F10 in Billing for the latest own bill, or select a bill in Past bills or Reports.
2. Reprint using current receipt settings. If printing fails, fix the printer and retry from history without taking payment again.

## Add incoming stock
1. Press Ctrl+2. Choose optional supplier and invoice details, then find each product.
2. Enter quantity, cost and relevant batch, expiry or selling price. Press Ctrl+S.
3. The till records the delivery and adds stock. If a declared new selling price differs, the New price decision controls how it applies to current stock, the delivery, or both as offered.

## Add a product
1. Press Ctrl+3 then Ctrl+N. Enter product name, selling price and relevant code, stock, category or medicine details.
2. Save with Ctrl+S. Correct any duplicate or invalid fields if shown.

## Fix a wrong price
1. Change the product’s catalogue price in Products. Existing sellable stock can still carry its batch price. Use the Stock in price decision when a delivery should change current batches, or use an owner’s bill price change for one sale.
2. For an Owner’s current bill use F4 on the selected item. For a paid bill use the approved correction flow.

## Print labels
1. Press Ctrl+8, find products and set the number of labels.
2. Choose paper and included fields. Use Ctrl+P, choose the device and print.

## Close-of-day report
1. Choose Today or Sales in Reports. Check period, sales, bills, discounts and payment mix. Owners can also check profit and activity.
2. Export PDF or Excel as needed. There is no formal till reconciliation or shift-close operation.

## Change receipt content
1. Owner opens Bill editor with Ctrl+5 and modifies receipt fields or selects a preset.
2. Check the sample, resolve warnings and save. Test print saves first.
3. Restore a previous version or resume an offered unsaved draft when needed.

## Ask AI
1. Owner enables and configures AI. Open with Ctrl+7 or Ctrl+J. Ask a question and review the answer.
2. For proposed writes, review and explicitly confirm as required. Till work continues when AI is unavailable.

## Update and backup
1. Owner checks Backups or starts Backup now. An installed copy checks for updates when eligible or on owner request.
2. On Update ready, choose Later or Restart now. Restart saves the current draft and backs up. Normal close can apply it after a backup.

## Lock and switch cashier
1. Ctrl+L locks outside Billing. Ctrl+Shift+L locks in Billing. Configured inactivity can also lock.
2. Enter the current user’s PIN to resume, or choose Sign in as someone else. The former account’s draft remains separate.

## Barcode cannot be found
1. Press F2 and try again with a scanner that sends Enter.
2. Search by name or code. Correct the catalogue barcode or add the product if needed.

## Printer is unavailable
1. Keep the recorded sale. Check device, paper, connection and Settings → Printer or the label printer chooser.
2. Test as appropriate. Find the sale and reprint. Automatic printing can skip silently with no printer configured.

## Power cut and reopening
1. Reopen and sign in as the same user. Open Billing and restore an offered draft.
2. Review quantities and history before taking payment again. Customer details and replacement context may be absent.
3. If data damage is detected, follow startup restore or support instructions.
