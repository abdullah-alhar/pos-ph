---
name: vetpos-billing-screen
description: Use when working on the Billing page, the right-hand bill panel, the bottom shortcut bar, the right-click menu, or the Past bills screen in VetPOS.
---

# Billing screen skill

Also read `vetpos-pos-design` first. Sizes there are the minimum.

## Layout at 1366 x 768
```
[ menu 80 px (auto narrow on Billing) ][ scan box + items table ........ ][ BILL PANEL 440 px ]
                                       [ shortcut button bar (big)      ]
```
- On Billing, collapse the left menu to narrow mode (icons only, 32 px) when the window is under 1500 px wide. Restore on leaving.
- **Right bill panel is WIDER:** 30% of the window, minimum 420 px, maximum 520 px. Today it is about 18% and feels squeezed.
- Panel top to bottom: bill title and item count, subtotal / discount lines (18 px), flexible space, **Amount due card** (label 16 px, number 64 px bold), **Pay button** 80 px high green with F12 chip, then a 2 x 2 grid of 56 px buttons with icons: Discount F6, Hold F8, Held F9, New Ctrl+N.
- Items table: row 64 px, item name 20 px bold, barcode 14 px muted, price/qty/total 20 px, qty - and + buttons 44 px, selected row has a teal left bar and soft teal background. Show "1 item, 1 unit" in the panel title.
- Scan box: 56 px high, always focused, big barcode icon.
- Ask AI button stays beside the scan box, 56 px high.
- **Bottom shortcut bar becomes real buttons** (48 px high, icon + name + key chip): Qty F3, Price F4, Discount F5, Remove Del, Past bills F7, Reprint F10, All keys F1. Today they are tiny grey text. They act on the selected row.
- Empty bill state: big barcode illustration area with one line "Scan a barcode or type a product name" so the table is not a blank white block.

## Right-click menu (only what is NOT already on screen)
Rule: never repeat an action that already has a big button on the screen. Pay, Discount, Hold, Held and New already live in the right panel, so they are NOT in the menu.

Right-click on the empty space of the Billing page (8 options, 3 groups, 340 px wide, rows 52 px, icons 28 px, text 18 px, key chips 14 px):
```
Old bills
  Past bills            F7        <- search, open, reprint, edit, return items
  Edit last bill        Ctrl+E    <- goes to Past bills with the last bill already open for editing
  Reprint last bill     F10
This sale
  Add customer          Ctrl+K
  Check product price   Ctrl+P
Shop
  Open cash drawer      Ctrl+D
  Lock screen           Ctrl+Shift+L
  Clear bill            Ctrl+Del  <- red text, asks to confirm
```
Right-click on a bill item row (4 options, they apply to that row):
```
  Change quantity  F3
  Change price     F4
  Item discount    F5
  Remove item      Del
```
- Opens next to the pointer, never goes off screen, opens in under 100 ms.
- Arrow keys, Enter, Esc, and the Menu key / Shift+F10 work.
- Greyed (not hidden) if the user has no permission, with a short reason.
- Log in `audit_log`: change price, edit last bill, open cash drawer, clear bill.
- Return / refund lives INSIDE Past bills (open a bill, choose Return items).

## "Past bills" (also called bill history)
- The name in the app is **Past bills** (F7).
- Layout: search on top (bill number, date, customer, item), list of bills on the left (row 64 px: number, time, total, cashier), selected bill preview on the right with big buttons: Reprint, Edit bill, Return items.
- "Edit last bill" opens this screen with the newest bill selected and the Edit mode on.
- Editing an old bill keeps a history (who, when, what changed) in `audit_log`. Stock and totals update correctly. Use LEFT JOIN so a bill with a deleted product still opens.

## Keyboard
Everything above works without the mouse. Scanner input never triggers shortcuts. See `docs/BILLING_CONTEXT_MENU.md`.

## Done when
All tests in the "Billing screen" section of `vetpos-ui-review` pass.
