# Keyboard and scanner

Each entry describes a key and context. Any role can use the stated key once it has access to the named screen, unless noted. Standard field editing and focus navigation use normal Windows behavior.

| Where | Key | Effect and restrictions |
|---|---|---|
| Signed in | Ctrl+0 | Home |
| Signed in | Ctrl+1 | Billing |
| Signed in | Ctrl+2 | Stock in |
| Signed in | Ctrl+3 | Products |
| Signed in | Ctrl+4 | Reports |
| Signed in | Ctrl+5 | Bill editor, Owner |
| Signed in | Ctrl+6 | Settings, Owner |
| Signed in | Ctrl+7 | AI Assistant |
| Signed in | Ctrl+8 | Labels |
| Signed in | Ctrl+J | Open or close Ask AI |
| Signed in | Ctrl+K | Search actions, except Add customer in Billing |
| Signed in | Ctrl+B | Toggle navigation preference, except with a selected bill item in Billing |
| Signed in | Ctrl+L | Lock, except Open last bill in Billing |
| Signed in | Ctrl+Shift+L | Log out, except Lock in Billing |
| Signed in | F1 | Keyboard shortcuts |
| Search actions | Up, Down, Enter, Esc | Cycle, execute, dismiss |
| Home destinations | Four arrow keys | Move among work destinations |
| Signed-in overlays | Esc | Close Search, Help or account actions. Ask AI has a focused Esc binding |
| Setup | Enter | Next field, or submit from PIN confirmation |
| Sign in | Enter from username | Focus PIN |
| Sign in | Horizontal arrows from PIN | Select another user when choices are visible |
| Sign in and lock | Digits, Backspace, Enter, Esc | Edit PIN, submit, clear nonempty PIN |
| Billing | F2 | Focus and select text in scan or search |
| Billing | F3, F4 | Edit quantity, edit price on this bill (Owner for price) |
| Billing | F5, F6 | Line discount, bill discount |
| Billing | F7 | Past bills |
| Billing | F8 | Hold |
| Billing | F9, Ctrl+H | Recall |
| Billing | F10 | Reprint latest own sale |
| Billing | F12 | Open payment |
| Billing | Ctrl+N | New bill |
| Billing | Ctrl+L, Ctrl+E | Open last bill, edit last bill (Ctrl+E Owner only) |
| Billing | Ctrl+K, Ctrl+P | Add customer, check product price |
| Billing | Ctrl+D | Open cash drawer, Owner |
| Billing | Ctrl+Delete | Clear bill after confirmation |
| Billing | Ctrl+Shift+L | Lock |
| Billing | Ctrl+B | Choose batch price group for selected item |
| Billing | Menu or Shift+F10 | Bill or item actions depending on focus and selection |
| Billing scan field | Enter, Up, Down, Esc | Submit, select a suggestion or bill item, clear query |
| Empty Billing scan field | Plus, minus, Delete | Increase or decrease selected quantity or remove selected item |
| Inline bill edit | Enter, Esc | Finish by moving focus or cancel |
| Past bills | Up, Down from search | Move through results |
| Past bills | F2, F4 | Edit or return eligible bill. Cashier approval required |
| Discount dialog | Tab, Shift+Tab | Form-specific focus navigation |
| Payment | C, K, B | Cash, debit/credit, bank transfer. Suppressed in reference or discount input |
| Payment | Enter | Add amount or finish. From discount input, apply discount and focus amount |
| Payment | F12, Esc | Finish with exact remaining cash, or go back to bill |
| Products | Ctrl+N, Ctrl+S, Esc | Add, save, leave open editor |
| Product editor and Settings forms | Enter | Advance in configured fields. Product editor submits save confirmation at its final eligible field |
| Stock in | Ctrl+S | Save delivery |
| Stock in or Labels search | Enter, Up, Down, Esc | Submit, move match selection, clear query |
| Stock in delivery fields | Enter | Move focus to next field |
| Labels | Ctrl+P | Print |
| Reports product lookup | Enter | Select first product |
| Bill editor | Ctrl+S, Ctrl+Z, Ctrl+Y, Ctrl+D | Save, undo, redo, duplicate |
| Bill editor | Ctrl+plus, Ctrl+minus | Change preview magnification with standard main keyboard keys |
| Bill editor | Alt+Up, Alt+Down | Change selected receipt element sequence |
| Bill editor | Delete, Esc | Remove selected element outside text entry, or clear selection outside focused choices |
| AI compose and receipt design AI | Enter, Shift+Enter | Send request or add newline |
| Generic dialogs | Tab, Shift+Tab, Enter, Esc | Move focus, confirm when permitted or dismiss |
| Single-choice dialogs | Up, Down, Enter | Select and accept |
| Startup failure | Enter, Esc | Close the startup error when its default action receives input |

The table groups paired actions. It has 62 contextual entries. The declarations for Ctrl+M (note), Ctrl+I (product info) and Ctrl+R (return item) have no active Billing keyboard binding. Return items can be reached through billing actions and Past bills. “Esc” is advertised for Notifications, but the dedicated signed-in handling does not cover Notifications alone.

## Scan path

1. Focus Billing’s scan or search field with F2. A keyboard-emulating scanner types into the focused field and should send Enter. Input is shared with typing. There is no separate detector based on the speed of key presses.
2. The query waits about 140 ms before suggestions. Enter chooses an active suggestion first, otherwise checks an exact barcode, then falls back to search. One result can be added immediately. Multiple results require a choice. No match produces “Nothing found for “{value}”. Check the name or scan again.”
3. A positive integer before an asterisk changes requested quantity, for example 3* followed by a barcode. A quantity alone with an asterisk can set the selected bill item.
4. Repeated matching eligible product and pricing conditions normally merge quantities. Stock and expiry limits still apply.
5. No global scanner redirection was found when a dialog owns focus. Input can reach the focused dialog field and its Enter action. Device-specific behavior and focus timing remain unverified.
