# Main prompt for the coding agent (paste this into Antigravity)

Read `AGENTS.md` first and follow it. Then do the tasks below in order. After each task, build and test it, then give me a short summary.

You are improving **VetPOS**, a point-of-sale app for vet pharmacies and shops. Users are cashiers on OLD laptops (5th/6th gen Intel U-series, 4 GB or 8 GB RAM). The app is mostly used with the keyboard. It must be fast, big, simple and never blank or break.

## Task 0 — Setup and measure
Find the real tech stack, back up the project and database, and measure startup time and memory before any change. Save to `docs/STACK_NOTES.md`.

## Task 1 — Login screen and update check
Problems now: the "Checking for updates... Skip / Run in background" box shows on the login screen. The login page looks old, has no animation, no pattern, and does not follow good UI/UX.
Do:
- Check for updates silently in the background. Do not show a box, Skip or Run in background buttons.
- If an update is ready, show a small, calm message after login (for example in the top bar): "Update ready. Restart when you finish work." Never interrupt a sale.
- Redesign the login screen following `docs/UI_UX_DESIGN.md`: modern, clean, big PIN keys, soft pattern background, simple light animations (opacity and transform only), full keyboard use (type digits, Backspace, Enter), clear wrong-PIN message with a small shake.
- Keep it light for old laptops.

## Task 2 — Loading screen
Replace the old loading screen with a fast, modern one: logo, short progress text with real steps (for example "Opening database", "Loading products"), light animation. It must appear within 300 ms of starting the app and must not slow startup.

## Task 3 — Home screen and left menu
Problems now: lots of useless information, big blank space, small icons, the AI Assistant icon is missing (shows an empty box), and AI shows up in three places.
Do:
- Redesign Home: big quick-action tiles (New sale first), today's sales, bills today, low stock list you can click, medicine expiry alerts, held bills, last 5 bills. Remove "VetPOS 1.0.2 is up to date" and other filler. No big empty areas.
- Left menu: bigger icons (at least 28 px), bigger rows (at least 52 px), show the keyboard shortcut, fix the missing AI Assistant icon, and keep ONE AI entry point.
- Follow `docs/UI_UX_DESIGN.md`.

## Task 4 — Bill editor repair (most important)
Problem now: I asked the AI to "change logo position to left and place shop name next to that". The bill became completely blank with no warning, and I could not fix it by hand. Undo reset it to the classic layout. Also the message said "AI assistant is switched off" but it still changed the bill.
Do everything in `docs/BILL_EDITOR.md`:
- Find and fix the root cause of the blank bill.
- Never allow a blank or invalid design to be applied or saved. Show a clear warning instead.
- AI changes must show as a preview with Apply and Discard. Respect the AI on/off setting.
- Make "logo left, shop name on the right side of it" work (use a two-column row).
- Make manual editing always work, even if the design is empty (add a "Restore default design" button).
- Add the extra editable features listed in `docs/BILL_EDITOR.md`.

## Task 5 — Right-click menu in Billing
Add the right-click menu (on the empty space of the billing page, and on item rows) listed in `docs/BILLING_CONTEXT_MENU.md`. Every action must also have a keyboard shortcut.

## Task 6 — Database check
Follow `docs/DATABASE.md`: use LEFT JOIN where it says, add the indexes, turn on safe fast settings, and add automatic backups.

## Task 7 — Old laptop performance pass
Follow `docs/PERFORMANCE_LOW_END.md`. Measure again and compare with Task 0. Add a "Lite mode" that turns off animations and shadows automatically on weak computers.

## Task 8 — Tests and final report
Follow `docs/TESTING.md`. Run all checks. Give me: what changed, before/after startup time and memory, test results, and anything left to do.
