# Alerts and notifications

Temporary messages acknowledge actions or explain a problem. Up to three can be present at once. Most expire after 3.5 seconds and errors after 6 seconds. A pointer resting on a message can extend its life, and selecting it dismisses it. Field validation can remain until corrected or cancelled. Confirmations wait for a choice. Braces indicate values supplied during use.

## Notifications

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| No current notice | “All clear” and “Nothing needs attention: stock and backups are fine.” | Signed-in users | Close Notifications. Backup notices are owner-only. |
| At least one product with zero or less stock meets the reorder rule | “{count} product(s) out of stock” | Signed-in users | Open the low-stock product list. The detail gives up to three distinct names. |
| At least one product with positive stock meets the reorder rule | “{count} product(s) running low” | Signed-in users | Open the low-stock product list. The detail names up to three products and quantities. |
| At least one bill has been held over two hours | “{count} bill has / bills have been on hold for over 2 hours” and “Recall and finish them, or discard them (F9 on the billing screen).” | Signed-in users | Open the held-bill list. The wording mentions discarding, but a corresponding action in the recall chooser has not been established. |
| No verified backup record, or last verified record is more than two days old | “No backup yet” or “No backup for more than 2 days” and “Make a backup now (Settings → Backups) so the shop's data is safe.” | Owner | Open Backups and make a backup. |
| Today has price changes, discounts or voids | “{count} price change(s), discount(s) or void(s) today” and “See who gave them in Reports → Discounts & price changes.” | Owner | Open the Changes report. The number counts all recorded actions of these kinds. |

The first refresh occurs 30 seconds after sign-in. The app then checks every three minutes and when Notifications opens. The indicator counts warning and danger entries. Informational entries are still available when that count is zero. Failures to refresh are recorded for support.

## Startup, sign-in and general errors

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| App or session opening | “Starting VetPOS…”, “Starting services…”, “Opening database…”, “Preparing sign-in…” or “Opening the till for {full name}…” | Person opening the app or signing in | Wait for setup, sign-in or Home. |
| Missing setup information or invalid PIN | “Enter the shop's name.”, “Enter your name.”, “A PIN is 4 to 8 digits.” or “The two PINs are not the same.” | First owner | Correct the stated information. |
| Sign-in requires an account or PIN | “Choose your name.”, “Type your username.”, “Type your PIN.” or “Type your PIN first.” | Person signing in | Provide the missing information. |
| Incorrect credentials | “Wrong username or PIN. {tries} tries left.”, “Too many wrong PINs. Wait 30 seconds.” or “Too many wrong PINs. Try again in {seconds} seconds.” | Person signing in | Correct credentials or wait. |
| Inactive account | “This account is switched off. Ask the owner.” | Person signing in | Ask an owner to reactivate it. |
| Wrong unlock PIN | “Wrong PIN. {tries} tries left.” or “Too many wrong PINs. Wait 30 seconds, or sign in as someone else.” | Locked session user | Wait, retry or switch user. |
| Own PIN update | “The new PINs are not the same.”, “Your current PIN is not right.” or “Your PIN is changed.” | Signed-in user | Correct the entry or continue after success. |
| Less than 500 MB storage available | “The disk is almost full ({available MB} MB free). Backups may fail — free some space.” | Person opening the app | Free disk space. |
| Unsupported system | “VetPOS needs Windows 10 (version 1809 or newer) or Windows 11. Please update Windows.” or “VetPOS needs 64-bit Windows.” | Person opening the app | Dismiss and use a supported computer. |
| Data folder unavailable | “VetPOS cannot create its data folder.” with failure details | Person opening the app | Dismiss and investigate the indicated issue. |
| Damaged shop data and backup found | “The shop's database file is damaged, so VetPOS cannot open it safely.” and “Restore the newest backup ({date or time}) now?” with a reference | Person opening the app | Accept recovery or decline to see the backup location and reference. |
| Automatic recovery fails | “The backup could not be restored automatically. Call support with this number: {reference}” | Person opening the app | Contact support. |
| Other startup failure | “VetPOS could not start” or “VetPOS could not start.” with details and a reference | Person opening the app | Open logs if offered, restart or contact support. |
| Unknown action or load error | “That did not work, but your data is safe. Try again; if it repeats, tell support: {reference}.” or “This could not be loaded ({reference}). Your data is safe.” | User doing the work | Retry or supply the reference. |

Known failures show a specific explanation for busy data, write access, disk full, simultaneous changes, duplicates, missing files, files open in another program, network timeout, low memory, printer problems and Windows blocking the app. Ordinary unexpected errors append “(ref {reference})”. Before temporary messages are available, the app can say “Something did not work, but your bills are safe and you can keep working.” with a reference. Business validation shows its own wording. Background work can log failures without interrupting the user.

## Billing, printing and stock

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| Saved unfinished draft when Billing first opens | “Restore the unfinished bill?” and “A bill with {count} item(s), {amount}, was not finished (the app closed or the power went off).” | Draft owner | Restore it or start a new bill. |
| Barcode or search misses | “Nothing found for “{text}”. Check the name or scan again.” | Billing user | Retry or search by name. |
| Product removed or inactive | “That product is switched off or was removed.” or ““{name}” can no longer be sold. Remove it from the bill.” | Billing user | Select an active product or remove the item. |
| Stock shortage | “No stock left{price qualifier} for {name}.” or “Only {count} {name} left{price qualifier}.” | Billing user | Change quantity or product. If allowed, the app adds “Selling anyway (allowed in Settings).” Expired stock can also be identified during save. |
| Invalid quantity, price or discount | “Quantity must be at least 1.”, “Type a price like 450 or 450.50.” or the limit-specific validation | Billing user | Correct the input. Price and quantity changes may require adjusting the discount first. |
| Restricted action | “Changing prices needs owner permission.”, “Editing a saved bill needs owner permission.” or “Opening the cash drawer needs owner permission.” | Cashier invoking the action | Ask the owner. The Past bills change flow can separately ask for an owner PIN. |
| Item removal, clearing, or new bill over current items | “Remove this item?”, “Clear the current bill?” or “Start a new bill?” | Billing user | Confirm or cancel. A new bill can first hold the current one. |
| Hold or recall | “Bill held. Press F9 to bring it back.”, “There are no held bills.”, “Finish or hold this bill first, then recall the other one.” or “That held bill is gone (someone recalled it).” | Billing user | Recall, finish current work or cancel. |
| Invalid, partial or incomplete payment | “Every payment must be more than zero.”, “Type an amount like 5000 or 5000.50.” or “Still to pay {amount}.” | Billing user | Correct input or add the remaining payment. |
| Save succeeds | “Bill #{number} saved” or “Bill #{number} saved · change {amount}” | Billing user | Give the indicated change and continue. |
| Printing disabled | “No receipt printer is set up (Settings → Printer).” | User requesting a manual print | Ask the owner to configure a printer. Automatic attempts may skip this warning. |
| Bill saved, printing fails | “The bill is saved, but it did not print. Press F10 to try again.” or the form with printer failure details | Billing user | Check the printer and retry. |
| Old bill edit or return | “Finish this bill first”, “That bill is already cancelled.”, “Change bill {number}?” or “Return items from bill {number}?” | Billing user | Finish or hold the active bill, choose an eligible saved bill and review the confirmation. |
| Owner approval needed | “Owner approval”, “Changing a saved bill needs the owner's PIN.” or “Voiding a bill needs the owner's PIN.” Invalid approval shows “Wrong owner PIN.” | Cashier requesting a protected change | Ask the owner or cancel. |
| Products cannot load or no products match | “Products could not be loaded. Try refreshing the list.” or “No products match. Change the search or the filter, or add a product.” | Products user | Refresh, change search or filter, or add a product. |
| Product change or removal | “Add this product?”, “Save the changes?” or “Remove {name}?” | Product editor, with owner required for removal | Review, confirm or cancel. |
| Stock delivery has invalid or missing details | “Add at least one item.”, “The invoice date is in the future.” or the corresponding product, quantity, pricing, batch, expiry or invoice error | Stock in user | Correct the stated field. |
| Different price on a new delivery | “New price for {product name}” | Stock in user | Choose how the product is sold with both prices present. |
| Label quantity or barcode missing | “Add products and the number of labels first.” or “Some products have no barcode; their labels print without one (use “Give barcode”).” | Labels user | Add quantities, generate a barcode or proceed without a barcode. |
| Reports cannot load or have no sales | “The report could not be loaded. Try refreshing.” or “No sales in this period” | Reports user | Refresh or change the period. |
| Void from Reports | “Void bill #{number}?” and “Write why (e.g. “customer returned all items”).” | Reports user | Supply a reason. A cashier also needs the owner's PIN. The app puts stock back and asks the user to return money separately. |

## Maintenance, receipt design and AI

| Trigger | Wording | Who sees it | What they can do |
|---|---|---|---|
| Backup succeeded | “Backup saved and checked: {file name}” | Owner | Verify the copy in Backups. |
| Restore requested | “Restore this backup?” On success, “Data restored” and “VetPOS will now restart to load the restored data.” | Owner | Confirm replacement. Invalid copies show specific failures before replacement. |
| Update ready | “Update ready. Restart when you finish work.” Later shows “The update installs by itself the next time VetPOS closes.” | Signed-in user | Select Later or Restart now. A failed pre-install backup defers installation. |
| Manual update progress or error | “Checking for updates…”, “Downloading VetPOS {version}…”, “Verifying VetPOS {version}…”, “Backing up your data before restart…” or “Restarting to install the update…” | Owner checking, or signed-in user restarting | Wait, cancel where offered or retry on failure. Automatic check and download errors are background-only. |
| Receipt design fails validation | “The receipt does not show the items bought.” or “The receipt does not show the total.” | Bill editor user | Add missing content or restore a valid design. |
| Invalid AI receipt change | “That change would break your bill, so I did not apply it. ({reason})” | Bill editor user | Change the request or edit manually. A valid preview gives Apply and Discard. |
| Design saved or sent to test printer | “Receipt design saved. New bills print like this.” or “Test receipt sent to the printer.” | Bill editor user | Inspect the design or output. |
| AI off or offline | “The AI assistant is switched off. The owner can switch it on in Settings → AI.” or “AI is offline: the AI service could not be reached. Check the internet connection.” | Assistant user | Ask the owner or check the service connection. Settings errors include missing key, rejected key, model, availability and usage limits. |
| AI change awaits decision | “Check the change below and press Confirm.” Cancel shows “Cancelled. Nothing was changed.” | Owner | Review, confirm or cancel. |
| Speech failed | “No speech was recognised. Try again or type your question.” or “Windows could not hear you. Check the microphone and installed speech language, or type your question.” | Assistant user | Retry, check the device or type. |

The wording catalog contains additional action prompts, empty states, confirmations, results and validation details for each workflow. **UNKNOWN** Live operating-system, printer driver, speech and AI provider wording depends on the environment and response.
