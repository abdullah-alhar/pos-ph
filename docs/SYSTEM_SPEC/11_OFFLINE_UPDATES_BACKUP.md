# Offline work, updates and backups

Billing, payment records, product and stock work, reports, local printing, settings, account access and backups use the local shop data. Labels need an accessible device. Network printer mode needs a path to that device. Optional AI needs a reachable configured provider. Updates can read from a remote source or an accessible local feed.

## Updates

1. After sign-in the first automatic check becomes eligible after about ten seconds. The till also needs at least ten seconds without keyboard or mouse-button activity and no open dialog, lock or loading operation.
2. The scheduler checks eligibility every five seconds. It ordinarily schedules checks two hours apart. Active use can cancel background work and schedule a five-minute retry. An owner can check manually. Portable copies do not self-update.
3. A downloaded update produces “Update ready. Restart when you finish work.” Restart now first saves the billing draft and verifies a backup before restart. Later dismisses the reminder. On close, the update waits until the draft and pre-update backup are ready. A failed backup defers installation.
4. Automatic failures are logged quietly. A manual failure can provide retry or connection guidance.

## Backups and restoration

- The background scheduler starts after 20 seconds and checks hourly. Daily backups are enabled by default. It creates the current day’s automatic backup when required. On exit, the separate backup check uses a 24-hour cutoff for the latest automatic or manual backup.
- An owner can create one immediately and configure another copy location. Verification is performed before it is listed as successful. The default retention is 30 ordinary backups, configurable from 3 to 365. The five recent special restore and update backups share a retention allowance.
- A restore checks that the requested backup exists and passes verification, then makes a safety copy of the current data before restoring. Old data is brought to the current version. Use the current backup or pre-restore copy if the selected historical backup omits new work.
- Startup recovery can offer the most recently written backup in the standard folder when damage is detected. The damaged files are renamed and retained if the move succeeds. This path is before sign-in and differs from the owner-only Settings restore.

## After interruption

A draft is saved per signed-in user after a short delay when cart data changes. Opening Billing after sign-in can offer to restore it or start new. The last change might not have reached disk. Customer details, unsaved payment composition and full replacement context are outside the draft. Bill editor has separate draft and saved versions. Sales are stored together with stock and payments, and duplicate checkout handling uses the particular cart’s identity. Check history after an interruption before collecting payment again.
