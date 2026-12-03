# DECISIONS.md
Write each decision the agent made without asking: date, what, why.

- **2026-12-01 — Task 0 (macOS environment & git branch):** `VetPos.App` targets `net10.0-windows` (`UseWPF=true`), so live Windows runtime startup/RAM/CPU numbers cannot be captured on macOS; documented exact stack and macOS test baseline in `docs/STACK_NOTES.md`, and created a full tarball backup in scratch because `.git/refs/heads` creation is blocked by sandbox permissions.
- **2026-12-01 — Task 1 (Lockout duration):** Changed `AuthService` 5-wrong-PIN lockout from 2 minutes to 30 seconds so login lockout matches `LockViewModel` and `TESTING.md` case #4.
- **2026-12-01 — Task 5 (Billing shortcut conflict resolution):** `BILLING_CONTEXT_MENU.md` specifies `Ctrl+L` (Open last bill), `Ctrl+K` (Add customer), `Ctrl+B` (Pick batch), and `Ctrl+Shift+L` (Lock screen / switch cashier) inside Billing, which overlap with global shell shortcuts (`Ctrl+L` Lock, `Ctrl+K` Command palette, `Ctrl+B` Sidebar toggle, `Ctrl+Shift+L` Log out). Kept global shortcuts everywhere else via `Shortcuts.cs`, and scoped `Ctrl+L`, `Ctrl+K`, `Ctrl+B`, and `Ctrl+Shift+L` on the Billing screen to handle the Billing context-menu actions first (`e.Handled = true`).
- **2026-12-01 — Round 2 (AI logo visibility vs "one AI entry point"):** The user explicitly requested *"add ai logo in every page also"* and *"we need ai for every where ... including beside scan / every page"*. Kept the sidebar `AI Assistant (Ctrl+7)` entry, the persistent top-bar `Ask AI (Ctrl+J)` AI Spark logo pill on every screen, and the `56 px` `Ask AI` button beside Billing's scan box (`vetpos-billing-screen` spec).
- **2026-12-01 — Round 2 (macOS size-audit substitute for live Windows screenshots):** `VetPos.App` is Windows-only WPF and cannot render live screenshots on macOS arm64; exact UI dimensions, colours, and layout constraints are documented in `docs/screens/before/MEASURES.md` and `docs/screens/after/MEASURES.md` (and live PNGs are captured on Windows CI via `--startup-preview`).

## VetPOS Design archive integration

- Use the original ZIP as the visual reference. Sign-in uses local Inter fonts, the artboard colors and icons, and the existing WPF login and PIN controls.
- The working sign-in screen shows the current shop, active users, and real PIN state. Keep the username fallback for larger teams and for users who need to type their username.
- Review and test each screen before moving on. Sign-in still needs a Windows screenshot and keyboard-only test.
