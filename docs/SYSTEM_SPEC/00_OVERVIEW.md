# VetPOS system overview

VetPOS 1.1.1 is a Windows point-of-sale system for veterinary pharmacies, pet shops and general retail. Staff identify products by barcode or name, prepare bills, take payment, hold and resume work, and issue receipts. Owners also oversee pricing, stock deliveries, expiry and reports, and manage staff, backups, printing, receipt content and optional AI. Core work uses local data. AI needs its configured provider and remote updates need a reachable feed. Money is in Sri Lankan rupees. The working date format is DD/MM/YYYY.

Priorities and intervals are workflow estimates.

| Priority | Cashier job | Frequency | Owner job | Frequency |
|---|---|---|---|---|
| 1 | Add sale items by barcode or name | Every sale | Keep the till working and resolve checkout issues | Throughout the day |
| 2 | Check quantity, price, stock and total | Every sale | Maintain product names, prices and medicine details | As products change |
| 3 | Take payment and give change | Every sale | Record deliveries, batches, dates and suppliers | Each delivery |
| 4 | Issue a receipt and start a new bill | Every sale | Resolve low stock, expiry and count discrepancies | Daily |
| 5 | Correct an item or apply a discount | During sales | Check sales, payment mix and recent bills | Daily |
| 6 | Look up a product, shelf price or barcode | As needed | Review discounts, price changes, voids and profit | Daily or weekly |
| 7 | Hold and recall a bill | During interruptions | Approve voids, returns and replacements | As needed |
| 8 | Sign in, lock or switch users | Each shift or break | Verify and restore backups | Routine and exceptional |
| 9 | Find and reprint a bill | As needed | Manage staff access | When staff change |
| 10 | Enter stock or print labels | When assigned | Configure receipts, devices, updates and AI | At setup and as needed |
