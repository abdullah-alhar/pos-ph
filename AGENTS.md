# AGENTS.md — VetPOS master instructions

Read this file first. Then read the file in `docs/` that matches your task.

## What this product is
VetPOS is a point-of-sale app for vet pharmacies and other small shops (pet shops, medicine shops, general retail).
- Works OFFLINE. Billing must never need internet.
- Used all day by cashiers, mostly on the KEYBOARD (with a barcode scanner).
- Clients use OLD laptops: Intel 5th/6th gen U-series (i3/i5), 4 GB or 8 GB RAM, often a slow hard drive.
- Currency: Sri Lankan Rupee (Rs). Date format: DD/MM/YYYY.
- Current version: 1.1.10.

## Step 0 — before you change anything
1. Detect the real tech stack by reading the project files (.csproj, package.json, etc.). The owner says it is ".NET". Do not guess. Write what you found at the top of `docs/STACK_NOTES.md`.
2. Find where the database file lives and what engine it is (SQLite is likely).
3. Make a git branch or a backup copy of the project and the database before editing.
4. Run the app once and note startup time and memory use. Save the numbers in `docs/STACK_NOTES.md`. This is your "before" measurement.

## The 8 golden rules
1. **Speed on old laptops comes first.** Every change must work well on 4 GB RAM and a 6th gen i5 U-series. See `docs/PERFORMANCE_LOW_END.md`.
2. **Keyboard first.** Every screen must be fully usable without a mouse. See `docs/UI_UX_DESIGN.md`.
3. **Big and simple.** Big icons, big buttons, big text, few words. No useless information.
4. **Never lose or blank the user's data.** Never save an empty or broken bill design. Always keep a backup and an undo. See `docs/BILL_EDITOR.md`.
5. **No silent failures.** If something fails, show a clear message in plain English and a button to fix it.
6. **Background work stays in the background.** Update checks, backups, syncing: never block the screen, never ask the cashier to choose.
7. **Use LEFT JOIN** when reading bills, items, products, customers and payments, so a missing or deleted row never makes a bill disappear. See `docs/DATABASE.md`.
8. **Plain English everywhere** in the UI text. Short sentences. No technical words for the cashier.

## Skills (read before UI work)
`.agent/skills/vetpos-pos-design`, `vetpos-billing-screen`, `vetpos-ui-review`, `vetpos-low-end-performance`. For any UI change use `vetpos-pos-design` first and finish with `vetpos-ui-review`. Main design size is 1366 x 768.

## Files in this setup
| File | Use it when |
|---|---|
| `docs/UI_UX_DESIGN.md` | Any screen, colour, icon, animation, layout |
| `docs/FRONTEND.md` | UI code, keyboard handling, loading, login, home |
| `docs/BACKEND.md` | Services, printing, updates, AI, error handling |
| `docs/DATABASE.md` | Any query, migration, backup |
| `docs/BILL_EDITOR.md` | Bill editor, receipt design, AI design helper |
| `docs/BILLING_CONTEXT_MENU.md` | Right-click menu and shortcuts in Billing |
| `docs/PERFORMANCE_LOW_END.md` | Anything that touches speed or memory |
| `docs/TESTING.md` | Before you say a task is done |
| `.agent/agents/*.md` | Sub-agents you can start for focused work |
| `PROMPT.md` | The main task list for this round of work |

## How to work
- Do one task at a time. After each task: build, run, test, then move on.
- Show the owner a short summary after each task: what changed, what files, how to test it.
- If something is unclear, make the safest choice and write it in `docs/DECISIONS.md`. Do not stop and ask for small things.
- Never delete user data, never change the database in a way that cannot be undone.
- Never add a big library for a small job. Check size and RAM cost first.
- Definition of done: it builds, it passes `docs/TESTING.md` checks for that area, and it was tried with the keyboard only.

## Sub-agents
Start these for focused work (files are in `.agent/agents/`):
`ui-designer`, `frontend-engineer`, `backend-engineer`, `database-engineer`, `bill-editor-specialist`, `performance-auditor`, `qa-tester`.
Run `performance-auditor` and `qa-tester` at the end of every big task.
