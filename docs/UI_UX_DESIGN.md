# UI_UX_DESIGN.md — VetPOS design system

Goal: a cashier on an old laptop can sell fast, with the keyboard, without thinking.

## 1. Core principles
1. **Speed over beauty.** Pretty is good only if it stays fast on a 4 GB laptop.
2. **Keyboard first.** Mouse is the backup. Touch screens should also work (big targets).
3. **One main action per screen.** It is big, green/teal, and always in the same place.
4. **Show only what the cashier needs now.** Remove filler text, version numbers, and "everything is OK" messages.
5. **Clear feedback in under 100 ms.** Press a key, see something change.
6. **Forgive mistakes.** Undo; confirm only for dangerous actions (clear bill, delete), never for normal ones.
7. **Plain English.** "Bill saved" not "Transaction committed".

## 2. Size rules (minimum) — updated in round 2
| Item | Minimum |
|---|---|
| Any text | 14 px |
| Body text | 16 px |
| Bill line item name | 20 px |
| Buttons (normal) | 52 px high |
| Main action (New sale) | 64 px high |
| Pay button | 80 px high |
| Space between buttons | 12 px |
| Menu row | 56 px high |
| Menu icons | 32 px |
| Home tile icons | 64 px |
| Stat numbers | 44 px bold |
| Amount due | 64 px bold |
| Screen titles | 32 px |

Main design size is 1366 x 768 (old laptops). The skill `.agent/skills/vetpos-pos-design` has the full visual direction and wins if it disagrees with this file.

Icons must always have a text label. Never show an icon alone, and never show a broken or empty icon. Use one icon set (for example Lucide or Fluent) as SVG, not many PNG files.

## 3. Colour
Keep the current teal brand. Use tokens (variables), never hard-coded colours.
- `--brand` teal (main buttons, selected menu row)
- `--brand-dark` dark teal (login side panel, headings)
- `--success` green (Pay)
- `--warning` amber (low stock, expiring)
- `--danger` red (errors, delete)
- `--bg` very light grey, `--surface` white, `--text` near black, `--muted` grey
- Text contrast must be at least 4.5:1. Do not use light grey on white for important text.

## 4. Typography
One font family. Use a system font (Segoe UI on Windows) so nothing extra is loaded. Receipts use a monospace font.

## 5. Layout patterns
- **Left menu:** wide mode (icon + name + shortcut) and narrow mode (icon only, 28 px+). Remember the user's choice.
- **Home:** top row of 3 big number cards. Under it: big action tiles in a grid (3 columns, tiles at least 120 px high). Under that: two lists side by side — "Low stock" and "Expiring soon". No empty blocks. If there is no data, show one friendly line and a button.
- **Billing:** search box on top (always focused), bill lines in the middle (big text), right panel with amount due and the Pay button. Shortcut hints at the bottom.
- **Forms:** one column, labels above fields, Enter moves to next field, last Enter saves.
- **Dialogs:** small, centered, one question, two buttons. Enter = main button, Esc = cancel.

## 6. Keyboard rules
- Every screen: first useful field is focused when the screen opens.
- Tab order follows reading order. Focus ring is always visible (3 px teal outline).
- Enter = confirm, Esc = cancel/back, arrows move in lists, Del removes the selected line.
- Global shortcuts: Ctrl+0 Home, Ctrl+1 Billing, Ctrl+2 Stock in, Ctrl+3 Products, Ctrl+4 Reports, Ctrl+5 Bill editor, Ctrl+6 Settings, Ctrl+7 AI, Ctrl+8 Labels, Ctrl+N new bill, F1 show all keys.
- Show each shortcut next to its button.
- Barcode scanners type fast characters plus Enter. Never let scanner input trigger a shortcut.

## 7. Animation (light only)
Use only `opacity` and `transform`. These are cheap for old computers.
- Screen change: fade + 8 px slide, 150 ms.
- Button press: scale 0.97, 80 ms.
- Wrong PIN: small shake, 250 ms.
- Loading logo: gentle fade/scale loop. No blur, no heavy shadows, no video, no big GIFs.
- Respect "reduce motion" and the app's **Lite mode** (animations off). Lite mode turns on automatically on weak computers (see `PERFORMANCE_LOW_END.md`).

## 8. Background pattern
A soft repeating pattern (paw prints / dots) as ONE small SVG, very low contrast, repeated with CSS. No large images, no blurred gradients.

## 9. Messages
- Success: small green message at the top right, gone in 3 seconds.
- Error: red box near the problem with a button that fixes it ("Restore default design").
- Never show a raw error code or stack trace to the cashier. Write it to the log file.
- Background things (updates, backups) use a small quiet message, never a blocking box.

## 10. Empty and loading states
- Loading a list: show 5 grey placeholder rows, not a spinner on a blank page.
- Empty list: one sentence and one button.
- Anything that takes over 1 second shows progress.

## 11. Checklist before finishing any screen
- [ ] Works with keyboard only
- [ ] All icons visible, at least 28 px, all with labels
- [ ] No empty big areas, no filler text
- [ ] Buttons at least 48 px
- [ ] Opens fast on a 4 GB laptop
- [ ] Error and empty states done
- [ ] Lite mode looks fine
