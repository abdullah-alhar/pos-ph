---
name: vetpos-pos-design
description: Use for ANY screen, component, icon, colour or layout change in VetPOS. Gives the visual direction, hard size rules, wireframes for Login, Home and the left menu, and a self-critique step. Read it before drawing anything.
---

# VetPOS design skill

You are the design lead for a point-of-sale app used all day by shop cashiers on old laptops. The owner rejected the first design: "it looks like a child made it", icons too small, too many thin-bordered white boxes, wasted space. Your job is a calm, strong, professional look that is also fast and easy.

## 1. Who and what (ground the design)
- Users: cashiers in vet pharmacies and pet shops in Sri Lanka. Long shifts, scanner in one hand, keyboard in the other. Some are not tech-comfortable.
- Main screen size: **1366 x 768** (most old laptops), often at 125–150% Windows scaling. Design for this FIRST. 1920 x 1080 is the second target.
- Primary job of the app: make a bill in under 10 seconds.
- Mood: dependable, clean, friendly, like a good cash register. Not playful, not corporate-grey.

## 2. Visual direction (follow this, do not fall back to the generic look)
**Structure creates hierarchy, not borders.**
- **Dark teal sidebar** (same colour family as the login side panel) with white icons and labels. The selected item is a filled, lighter teal pill. This gives the app a clear spine and matches the login screen.
- **Content area** is a soft off-white background. Cards are white with ONE soft shadow level and a 14 px radius. No thin grey outline on every box.
- **Numbers are heroes.** Key numbers (sales, amount due, stock count) are 40–56 px, bold. Labels are small and quiet.
- **Colour means something:** teal = go/primary, green = pay/success, amber = low stock/expiring soon, red = out of stock/danger/delete. Status shows as a filled chip, never as plain grey text.
- **One memorable element per screen:** Login = the big PIN keys. Home = the big New sale button. Billing = the huge amount due and Pay button. Keep everything else quiet.
- Do NOT use: purple gradients, glassmorphism, blur, neon, tiny pastel chips, all-caps labels above every heading, a card around every single thing, identical rounded boxes of the same size for unequal things.

## 3. Palette (tokens, adapt the hex to the brand teal already in the app)
```
--teal-900  #0F3D44   sidebar, login panel
--teal-700  #14595F   hover on dark
--teal-600  #0F8B8D   primary buttons, selected pill, focus ring
--teal-100  #DDF1F0   soft highlight
--green-600 #16A34A   Pay, success
--amber-500 #F59E0B   warning chip text on --amber-100 #FEF3C7
--red-600   #DC2626   danger on --red-100 #FEE2E2
--ink       #0F1F24   main text
--muted     #52646A   secondary text (contrast 4.5:1 on white)
--bg        #F3F6F6   page background
--surface   #FFFFFF   cards
```
Keep tokens in ONE file (see `tokens.css`; if the UI is not CSS-based, make the same names in the project's own resource system).

## 4. Hard size rules (never go below)
| Thing | Size |
|---|---|
| Any text | 14 px minimum (no exceptions, also shortcut chips) |
| Body text | 16 px |
| Bill line item name | 20 px |
| Sidebar label | 18 px |
| Sidebar icon | **32 px**, row height 56 px |
| Home tile icon | **64 px**, tile height 150 px or more |
| Button height | 52 px normal, 64 px main, 80 px for Pay |
| Stat numbers | 44 px bold |
| Amount due | 64 px bold |
| Screen title | 32 px bold |
| Click / touch target | 48 x 48 px minimum |
| Space between buttons | 12 px |
| Card padding | 20–24 px |
Icons: one set only (Lucide or Phosphor), as inline SVG, 2 px strokes, same style everywhere. Bundle only the icons used. Every icon has a text label next to it. A missing icon shows a fallback icon, never an empty box.

## 5. Type
One font, bundled with the app (offline app: never load fonts from the internet). Subset it to Latin; fall back to Nirmala UI for Sinhala/Tamil. Use weights 400, 600, 700 only. Tabular (equal-width) digits for all money and quantities so columns line up. Line length under 80 characters. Sentence case everywhere.

## 6. Layout wireframes (1366 x 768)

### Left menu (dark teal, 248 px wide, narrow mode 80 px)
```
[logo] VetPOS
 Search            Ctrl+K
 Home              Ctrl+0   <- selected = filled pill
 Billing           Ctrl+1
 Stock in          Ctrl+2
 Products          Ctrl+3
 Reports           Ctrl+4
 Labels            Ctrl+8
 Bill editor       Ctrl+5
 Settings          Ctrl+6
 AI Assistant      Ctrl+7   (one AI entry only)
 ----------------------------
 [bell 2]  [T] test   [<]    <- one compact row
```
Must fit 768 px height with NO scrolling. Shortcut text is a small chip on the right.

### Home (no scrolling at 1366 x 768)
```
Home                                              [ NEW SALE  Ctrl+1 ]  <- 72 px high, filled teal, 36 px icon
Tuesday, 01/12/2026

[ Sales today   ]  [ Bills today ]  [ Low stock 3 ]     <- big numbers, 44 px
[ Rs 0.00       ]  [ 0           ]  [ (amber) click ]

[ Stock in ] [ Products ] [ Reports ] [ Bill editor ]    <- 4 big tiles, 64 px icon, label only
                                                          (no long description, no shortcut text inside)
Needs attention                          Today
[Low stock list, rows 64 px, chips]      [Held bills]
[Expiring soon list]                     [Last 5 bills, rows 56 px]
```
- The sidebar already lists every screen, so Home must NOT repeat the whole menu as small cards. It shows what needs attention plus a few big shortcuts.
- Empty lists show ONE friendly line and ONE button, in a smaller card. No giant blank boxes.
- Low stock rows: name, "reorder at 4", and a coloured chip ("0 left" red, "2 left" amber). Click opens the product.

### Login (keep the current structure, polish it)
Big PIN keys 80 px, dots 20 px, wrong PIN shake. The paw pattern stays, even lower contrast. Card has one soft shadow.

## 7. Motion (cheap only)
`opacity` and `transform` only, 120–180 ms. Motion answers an action (open menu, press key, change screen). No decorative loops except the loading logo. Lite mode removes all motion.

## 8. Words
Plain verbs, sentence case, no jargon. "Save bill", not "Submit". Same word for the same action everywhere. Errors say what happened and how to fix it, with a fix button. Empty states invite action ("No bills yet. Start a sale").

## 9. Process (do not skip)
1. **Plan first.** Write `docs/DESIGN_PLAN.md`: palette, type, 3 ASCII wireframes (Home, Billing, menu), and what makes each screen memorable. Then compare the plan with the "generic POS template" you would make for any shop. If it looks the same, change it and write what you changed.
2. **Build** with tokens, never hard-coded values.
3. **Screenshot** every changed screen at 1366x768 (100% and 125% scaling) and 1920x1080. If you cannot take screenshots, measure sizes from the UI and list them in your report.
4. **Critique** with the `vetpos-ui-review` skill. Fix everything that fails. Then remove one decoration (Chanel rule).
5. Only then say it is done.
