# BACKEND.md

Stack note: the owner says the app is ".NET". Confirm the real language (C# is most likely) in `STACK_NOTES.md` and follow its normal style.

## Structure
Keep layers separate: UI -> Services -> Data access -> Database. UI never talks to the database directly.
Suggested services: `BillingService`, `StockService`, `ProductService`, `ReportService`, `PrintService`, `BillDesignService`, `UpdateService`, `BackupService`, `AiService`, `SettingsService`.

## Rules
- All database and file work is async or on a background thread. Never freeze the screen.
- Every service method returns a clear result (success, or error with a plain-English message). No silent catch blocks. Log details to a log file (keep 5 files x 2 MB).
- Billing works fully offline. Online features (updates, AI) must fail quietly and never affect billing.
- Money: use decimal, never float. Round to 2 places in one single place in code.
- Bill numbers: unique, increasing, created inside a database transaction.
- Saving a sale is ONE transaction: bill + items + payment + stock change. All or nothing.
- Keep memory small: never load all products or all bills into memory.

## Update service
- Check on a background timer 10 seconds after login, then every few hours.
- Download in the background with low priority. Verify the file hash before offering to install.
- Never show a blocking dialog. Report state to the UI: `none | downloading | ready | failed`.
- If it fails, try again later and write to the log. Say nothing to the cashier.

## AI service
- Read the "AI enabled" setting before EVERY AI call. If it is off, do nothing and say: "AI is switched off. The owner can switch it on in Settings > AI." Change no data.
- AI never writes directly to data. It returns a proposal. The user presses Apply or Discard. See `BILL_EDITOR.md`.
- Timeout 20 seconds. On failure show a clear message. Never block billing.

## Printing
- Print on a background thread. Support 80 mm and 58 mm. Test print button.
- If the printer is missing, show "Printer not found" with a "Choose printer" button. The sale is already saved, so nothing is lost.

## Error handling
- Global handler for unexpected errors: friendly message, save the log, keep the app open, never lose the current bill (auto-save the open bill draft every few seconds).

## Done when
`TESTING.md` sections "Billing", "Offline", "Login and update" and "Bill editor" pass.
