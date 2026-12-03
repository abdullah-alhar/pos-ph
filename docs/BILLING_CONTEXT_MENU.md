# BILLING_CONTEXT_MENU.md (version 2 — replaces the old long list)

The menu only has actions that are NOT already shown as big buttons on the Billing screen. Pay, Discount, Hold, Held and New bill are in the right panel, so they are not here.

## Right-click on the empty space (8 options)
| Group | Action | Shortcut | What it does |
|---|---|---|---|
| Old bills | Past bills | F7 | Opens the Past bills screen (search, open, reprint, edit, return) |
| Old bills | Edit last bill | Ctrl+E | Opens Past bills with the newest bill selected and edit mode on |
| Old bills | Reprint last bill | F10 | Prints the latest bill again with "COPY" |
| This sale | Add customer | Ctrl+K | Name / phone, optional |
| This sale | Check product price | Ctrl+P | Quick lookup without adding |
| Shop | Open cash drawer | Ctrl+D | Needs permission, logged |
| Shop | Lock screen | Ctrl+Shift+L | Keeps the current bill safe, switch cashier |
| Shop | Clear bill | Ctrl+Del | Red, always asks to confirm |

## Right-click on a bill item row (4 options)
Change quantity F3, Change price F4 (permission), Item discount F5, Remove item Del.

## Rules
- Width 340 px, rows 52 px, icons 28 px, text 18 px, shortcut chips 14 px. Groups separated by a line.
- Opens next to the pointer, stays on screen, opens in under 100 ms.
- Arrow keys, Enter, Esc, Menu key / Shift+F10.
- Grey out (do not hide) actions without permission and say why in one short line.
- Log in `audit_log`: edit last bill, change price, open cash drawer, clear bill.
- Return / refund is inside Past bills, not in this menu.
- Do not add more options without the owner asking.
