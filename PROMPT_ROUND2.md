# Round 2 prompt (paste into Antigravity)

Read `AGENTS.md` and the four skills in `.agent/skills/` first. The owner is NOT happy with round 1: the Home screen and menus look childish, icons are too small, many identical thin-bordered white boxes, wasted space. Do this round properly. Commit after each task.

## R0 — Before screenshots
Take "before" screenshots (Login, Loading, Home, Billing empty and with items, right-click menu, Past bills, Bill editor, Settings) at 1366x768 (100% and 125%) and 1920x1080 into `docs/screens/before/`. If you cannot take screenshots, measure sizes and list them in `docs/screens/before/MEASURES.md`.

## R1 — Design plan (do not code yet)
Following `vetpos-pos-design`, write `docs/DESIGN_PLAN.md`: palette, one font, one icon set, ASCII wireframes for Home, Billing and the menus, the memorable element per screen. Compare with a generic POS template and change anything generic. Then continue.

## R2 — Design system and left menu
Create the tokens file and shared components (button, chip, card, stat card, tile, list row, menu, dialog). Rebuild the left menu: dark teal, 32 px icons, 56 px rows, fits 768 px height with no scroll, one AI entry, fixed icons, compact bottom row (bell, user, narrow toggle).

## R3 — Home
Rebuild Home as in the skill wireframe: big New sale button, 3 big number cards, 4 big tiles with 64 px icons and label only, "Needs attention" lists (low stock with coloured chips, expiring, held bills), last 5 bills. No repeat of the whole menu. No scrolling at 1366x768. No giant empty cards.

## R4 — Billing screen
Follow `vetpos-billing-screen`: right panel wider (30%, 420–520 px), auto narrow menu on Billing, huge amount due, 80 px Pay button, 2x2 icon buttons, 64 px item rows, real 48 px bottom shortcut buttons, nice empty state.

## R5 — Right-click menu v2
Implement exactly `docs/BILLING_CONTEXT_MENU.md` (8 options on empty space, 4 on an item row). Remove everything that already has a big button on screen. "Edit last bill" opens Past bills with the newest bill selected in edit mode.

## R6 — Past bills screen
List on the left, preview on the right, big buttons Reprint / Edit bill / Return items. Edits are logged. LEFT JOIN so deleted products never break a bill.

## R7 — Other screens
Bring Stock in, Products, Reports, Labels, Settings, Login and Loading into the same design system (tokens, sizes, icons). Do not add new features here.

## R8 — Review and report
Run `vetpos-ui-review` completely. Take "after" screenshots into `docs/screens/after/`. Run the performance check from `vetpos-low-end-performance`. Final report: what changed, gate pass/fail list, test results, before/after memory and startup, what is still weak.
