---
name: vetpos-ui-review
description: Use after changing any VetPOS screen, before saying it is done. A strict checklist and test list that checks sizes, keyboard use, speed and look at 1366x768 and 1920x1080.
---

# UI review skill (quality gate)

Be a strict reviewer. The owner already rejected one design. Do not defend your work; find what is wrong.

## Step 1: screenshots (before and after)
Save to `docs/screens/before/` and `docs/screens/after/` for: Login, Loading, Home, Billing (empty and with items), right-click menus, Past bills, Bill editor, Settings. Sizes: 1366x768 at 100% and at 125% scaling, and 1920x1080. If you cannot take screenshots, measure real sizes from the UI and list them in the report.

## Step 2: hard gates (all must pass, else not done)
- [ ] No text under 14 px anywhere (including chips and hints)
- [ ] Sidebar icons 32 px, rows 56 px; Home tile icons 64 px
- [ ] Buttons 52 px or more, Pay 80 px, no click target under 48 px
- [ ] Billing right panel is at least 420 px (or 30%) wide
- [ ] Bottom shortcut bar uses real 48 px buttons
- [ ] Right-click menu has exactly the options in `vetpos-billing-screen` and none that duplicate on-screen buttons
- [ ] Home and Billing fit 1366x768 with no scrolling and no big empty block
- [ ] Every icon renders (AI Assistant too) and has a label
- [ ] Contrast 4.5:1 for all text; focus ring visible
- [ ] Colours come from tokens only
- [ ] Only one AI entry point
- [ ] Works at 125% and 150% scaling without clipped text

## Step 3: design questions (answer honestly in the report)
1. Would this look the same for any random shop app? What is specific to VetPOS?
2. What is the ONE memorable element on each screen?
3. Are there boxes with no reason to exist? Remove them.
4. Is there more than one font, more than one icon style, or more than 3 corner radii? Fix.
5. Is the most important number the biggest thing on the screen?
6. Remove one decoration.

## Step 4: test cases
Billing screen
1. Right-click empty space -> 8 options in 3 groups, opens in under 100 ms.
2. Choose "Edit last bill" -> Past bills opens with the newest bill selected in edit mode.
3. Right-click an item row -> 4 options; each changes only that row.
4. Press Menu key / Shift+F10 -> menu opens; arrows + Enter work; Esc closes.
5. Resize to 1366x768 -> menu auto narrow, right panel 420 px+, nothing clipped.
6. Scan 20 items fast -> no lag, no shortcut fired by scanner.
7. Click each bottom bar button -> same result as its key.
Home
8. At 1366x768 no scrollbar; low stock row click opens that product.
9. With no data -> short friendly empty states, no giant blank cards.
Login
10. Type PIN on keyboard -> dots fill; wrong PIN -> shake, clears.
11. No update box; update status never blocks.
Look and feel
12. Every screen follows tokens (search code for hard-coded colours; none allowed).
13. Lite mode -> no animation, still looks good.
Performance
14. Idle memory and CPU measured, compare to `docs/PERFORMANCE_LOW_END.md` targets.
15. Open Home, Billing, Past bills 10 times each -> memory does not keep growing.

## Step 5: report
List: what changed, before/after screenshot paths, each gate pass/fail, test results, what is still weak. Do not hide failures.
