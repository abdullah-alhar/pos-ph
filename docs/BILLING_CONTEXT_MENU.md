# BILLING_CONTEXT_MENU.md

Goal: fast access to common actions by right-click. Every item also has a keyboard shortcut (shown on the right). The Menu key or Shift+F10 opens it from the keyboard.

## A. Right-click on the empty space of the Billing page
| Action | Shortcut | Notes |
|---|---|---|
| New bill | Ctrl+N | Asks only if the current bill has items (offer "Hold it first") |
| Hold bill | F8 | Parks the current bill |
| Recall held bill | Ctrl+H | List of held bills |
| **Open last bill** | Ctrl+L | Most recent bill, read-only view |
| Past bills | F7 | Search by number, date, customer |
| Reprint last bill | F10 | Prints again with "COPY" |
| Edit last bill | Ctrl+E | Needs permission, logged |
| Bill discount | F6 | |
| Add customer | Ctrl+K | Name / phone, optional |
| Add note to bill | Ctrl+M | Prints if the design has a note line |
| Return / refund item | Ctrl+R | Pick from a past bill |
| Check product price | Ctrl+P | Quick lookup without adding |
| Open cash drawer | Ctrl+D | Needs permission, logged |
| Clear bill | Ctrl+Del | Always asks to confirm |
| Lock screen / switch cashier | Ctrl+Shift+L | Keeps the current bill safe |
| All shortcuts | F1 | |

## B. Right-click on a bill item row
| Action | Shortcut |
|---|---|
| Change quantity | F3 |
| Change price | F4 (needs permission) |
| Item discount | F5 |
| Remove item | Del |
| Add one more | + |
| Product info (stock, batch, expiry) | Ctrl+I |
| Pick batch | Ctrl+B (medicine with expiry) |

## C. Rules
- Menu opens near the pointer, stays on screen, rows at least 44 px high, icons 24 px + text.
- Arrow keys move, Enter chooses, Esc closes. Mouse works too.
- Grey out (do not hide) actions the user has no permission for, with a short reason.
- Opening the menu takes under 100 ms.
- Log sensitive actions (change price, discount, open drawer, clear bill, edit old bill) in `audit_log`.
- Do not change existing shortcuts without telling the owner. Fix conflicts in the shortcuts file and write them in `docs/DECISIONS.md`.
