# DATABASE.md

Find the real engine first (SQLite is likely because the app works offline). Write it in `STACK_NOTES.md`.

## Safe settings (SQLite)
```
PRAGMA journal_mode = WAL;
PRAGMA synchronous = NORMAL;
PRAGMA foreign_keys = ON;
PRAGMA temp_store = MEMORY;
PRAGMA cache_size = -16000;   -- about 16 MB, safe for 4 GB laptops
PRAGMA busy_timeout = 5000;
```
Do not use huge caches or memory-mapped files on 4 GB machines.

## LEFT JOIN rule (important)
The owner requires LEFT JOIN. Reason: if a product, customer, cashier or payment row is missing or was deleted, an INNER JOIN makes the whole bill line (or the whole bill) disappear. That looks like "my bill is blank".
- Start from the main table and LEFT JOIN the others:
  `bills` LEFT JOIN `bill_items` LEFT JOIN `products` LEFT JOIN `payments` LEFT JOIN `users` LEFT JOIN `customers`.
- Handle NULLs in code: show the saved name/price from the bill line (`item_name`, `unit_price`), not the live product row.
- **Save a snapshot on every bill line** (name, barcode, unit price, cost, discount) so old bills never depend on a product still existing.
- Search the whole project for INNER JOIN and plain `JOIN`. Change them to LEFT JOIN when they read bills, items, payments, receipts or reports. Keep INNER JOIN only where hiding rows is truly wanted, with a comment saying why.
- Reports: LEFT JOIN + COALESCE(value, 0) so missing data counts as zero, not as missing rows.
- Bill editor: load the design with LEFT JOIN to the template/settings, and fall back to the Classic design if nothing is found.

## Suggested tables (adapt to the real ones)
`products`, `product_batches` (batch no, expiry date, qty), `stock_movements`, `bills`, `bill_items`, `payments`, `held_bills`, `users`, `customers`, `settings`, `bill_designs`, `bill_design_history`, `audit_log`.

### `bill_designs` and history
- `bill_designs(id, name, paper_mm, json, is_default, is_valid, updated_at)`
- `bill_design_history(id, design_id, json, source, created_at)` where source is `manual | ai | restore`.
- Before ANY design change (manual save, AI apply, restore) insert the old JSON into history. Keep the last 30 per design.
- A built-in read-only "Classic" design must always exist and can never be deleted.

## Indexes (add if missing)
- `products(barcode)`, `products(name)` (or a lowercase search column)
- `bill_items(bill_id)`, `bill_items(product_id)`
- `bills(created_at)`, `bills(bill_no)` unique
- `payments(bill_id)`
- `product_batches(product_id, expiry_date)`
- `stock_movements(product_id, created_at)`

## Migrations
- Keep a `schema_version` table. Each migration is a numbered script that runs once, inside a transaction.
- Back up the database file before running a migration.
- Never drop columns or tables that hold user data.

## Backups
- Automatic daily backup to a `Backups` folder (use the SQLite online backup, not a plain file copy while open). Keep the last 14.
- Runs in the background at low priority, never during payment.
- Also back up on app close if the last backup is older than 24 hours.
- Settings > Backup has "Back up now" and "Restore".

## Speed
- Product search: `LIKE 'text%'` on the indexed column first, then a contains search if few results. Limit 30 rows.
- Past bills and reports: page results (50 rows). Never `SELECT *` on big tables.
- Use parameters, never string-joined SQL.
- Run `PRAGMA optimize` on app close. `VACUUM` only manually.

## Done when
`TESTING.md` section "Database" passes, including "deleted product still shows on old bill".
