# BILL_EDITOR.md

## What went wrong (real bug)
The owner told the AI: "change logo position to left and place shop name next to that".
1. The editor said the AI was switched off, yet the AI still changed the design.
2. The bill became fully blank: no layers, no preview, no warning.
3. The "Check" panel showed errors ("does not show items", "does not show total"), but the owner could not fix it by hand.
4. "undo" reset everything to the classic layout.
The AI also misunderstood: "next to" means beside (left/right), not "above".

## Likely causes — investigate each
- The AI returned a whole new design (empty or invalid) and the code saved it without checking.
- The Logo layer only supports left/center/right and has no "text beside logo" option, so the AI had no valid way to do it.
- A query used INNER JOIN, or a null design loaded as empty.
- The AI on/off setting is not checked in the code path that applies changes.
- Undo/reset replaces the user's design instead of restoring the previous version.

## Hard rules
1. **Validate before apply.** A design is valid only if it has at least an Items layer and a Total layer, and no unknown layer types. If not valid: do not apply, do not save, show "That change would break your bill, so I did not apply it."
2. **Never allow zero layers.** If layers become empty, show a red banner at the top with a big "Restore default design" button. The "Add to the bill" buttons must still work.
3. **AI gives patches, not whole designs.** The AI returns small operations (for example `move_layer`, `set_layout`, `set_text_size`). Code applies them to a COPY, validates, and shows a **preview with Apply and Discard**. Nothing changes until Apply.
4. **Respect the AI setting.** If AI is off, show the message and make no change.
5. **Snapshot before every change** (manual save, AI apply, restore). Keep 30 versions. Add a "Versions" button to go back to any of them.
6. **Undo/redo** (Ctrl+Z / Ctrl+Y) goes step by step in the current session. It must never wipe the design.
7. **Save is blocked** for an invalid design, with the reason in plain English and a button that fixes it. The Check panel buttons ("Add items", "Add total") must work.
8. **Autosave a draft** every 10 seconds. If the app closes, offer "Restore unsaved changes".
9. **Classic design** is built in. "Reset to Classic" is always available.

## Make "logo left, shop name beside it" work
Use the **Two columns** layer: left cell = Logo, right cell = Shop name (plus optional address/phone). Add layout choices to the Logo layer:
- Logo only (left / center / right)
- Logo left + text on the right
- Logo right + text on the left
- Logo above text (current)
The AI must map "next to / beside" to a two-column layout.

## Extra editable features to add
- **Text:** font size (small, normal, big, huge), bold, italic, underline, align, uppercase, line spacing; insert fields (shop name, address, phone, bill no, date, time, cashier, customer, payment type).
- **Logo:** size (S/M/L or mm width), position, black-and-white mode for thermal printers, hide.
- **Line:** style (solid, dashed, dotted, double), thickness, character used.
- **Space:** height in mm.
- **Two columns:** left/right text, ratio (50/50, 70/30), align each side, field insertion.
- **Items:** show/hide columns (no, name, qty, unit price, discount, total), one-line or two-line items, barcode under item, batch and expiry (useful for medicine), font size, item discount line.
- **Total:** size, show/hide subtotal, discounts, rounding, "You saved" amount, tax if used.
- **Payment:** cash, card, change, balance.
- **Bill barcode / QR code:** size, position, content (bill number, website, payment link).
- **Messages:** top and bottom, return policy, multiple lines; check Sinhala/Tamil text prints correctly.
- **Signature layer.**
- **Paper:** 80 mm / 58 mm, left/right/top/bottom margin, auto cut, open cash drawer, copies, "COPY" mark for reprints.
- **Whole bill:** default font, base font size, characters per line.
- **Layers panel:** drag to reorder, show/hide (eye), lock, duplicate, delete, rename, click a line on the preview to select its layer, arrow keys nudge up/down, Delete removes the selected layer (undo works).
- **Templates:** save design as template; built-in "Classic", "Compact (save paper)", "Big and clear", "Pharmacy (batch + expiry)"; import/export design file.
- **Preview:** real "My latest bill" data and sample data; Test print; Printer view.
- **Save paper (remove empty lines)** must never remove required layers.

## Manual editing always possible
Even with an empty or broken design, the "Add to the bill" buttons must add layers and the Check panel must offer working fixes. Test this by loading an empty design on purpose.

## Check panel
Keep Error / Warning / Tip. Every message has a working fix button. Required: items, total. Recommended: bill number or barcode, payment/change.

## Done when
All tests in `TESTING.md` section "Bill editor" pass, especially "AI sends empty design" (must be rejected) and "logo left + name beside" (must work).
