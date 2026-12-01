# FRONTEND.md

Read `UI_UX_DESIGN.md` first. This file is about how to build the UI.

## Rules
- Put colours, sizes, spacing in ONE tokens file (CSS variables or resource dictionary). No hard-coded values in screens.
- Build small reusable parts: `BigButton`, `NavItem`, `StatCard`, `ActionTile`, `Dialog`, `Toast`, `PinPad`, `EmptyState`, `ShortcutHint`.
- One icon system. Fix the AI Assistant icon (it shows an empty box now). If an icon is missing, show a fallback icon, never an empty box.
- Keep ONE AI entry point (menu item). Remove duplicates (menu + "Ask AI" + floating button).
- All shortcuts live in one `shortcuts` file. One place to see, one place to change. F1 shows them.
- Scanner input: detect fast typing (many characters within ~50 ms ending with Enter) and send it to the search/barcode box, not to shortcuts.
- Do not block the UI thread. Database, printing, update checks and AI calls run in the background and report back.
- Long lists (products, past bills) must be virtualized or paged (50 rows at a time).
- Debounce product search by 150–250 ms, and search locally.
- Load heavy screens (Reports, Bill editor, AI) only when opened.

## Login screen
- Silent update check in the background. No Skip / Run in background buttons.
- Big PIN keys (at least 72 px), keyboard digits work, Backspace deletes, Enter submits.
- Wrong PIN: shake and clear. After 5 wrong tries wait 30 seconds.
- Keep the clock and date on the side panel, remove extra text.
- "Sign in with a username" stays as a clear text button.

## Loading screen
- Show within 300 ms. Logo + real step text + thin progress bar.
- Do the real loading in the background while it shows.
- No fake delays.

## Home screen
Cards: Sales today, Bills today, Low stock. Tiles: New sale, Stock in, Products, Reports, Labels, Bill editor, Settings, AI. Lists: Low stock (click opens the product), Expiring soon, Held bills, Last 5 bills. Remove the update/version line (put the version in Settings > About).

## Update message
After login, if an update is downloaded: small top bar message with "Restart now" and "Later". Install only when the user chooses, or when the app closes. Never during a sale.

## Accessibility
Visible focus, labels on all buttons, contrast 4.5:1, text scales to 125% without breaking.

## Done when
It matches the `UI_UX_DESIGN.md` checklist and `TESTING.md` sections "Login and update" and "UI and keyboard".
