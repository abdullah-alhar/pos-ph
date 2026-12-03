# DESIGN_PLAN.md — VetPOS Round 2 Plan (R1)

Designed primarily for **1366 x 768** (100% and 125% Windows scaling) on Intel 5th/6th gen U-series laptops (4–8 GB RAM), and scales cleanly to **1920 x 1080**.

---

## 1. Unified Colour Tokens (`Colors.Light.xaml`)

| Token | Hex | Role |
|---|---|---|
| `Color.Sidebar` / `Color.Brand` | `#0F3D44` | Dark teal spine (left sidebar & Login brand panel) |
| `Color.SidebarHover` | `#14595F` | Hover fill on dark teal sidebar |
| `Color.Accent` / `Color.SidebarAccent` | `#0F8B8D` | Primary buttons, selected sidebar pill, focus ring |
| `Color.AccentHover` / `Color.AccentPressed` | `#0B6B6D` / `#084F51` | Primary hover & pressed |
| `Color.AccentSoft` / `Color.AccentText` | `#DDF1F0` / `#0B5E60` | Soft teal tint & high-contrast accent text |
| `Color.Background` | `#F3F6F6` | Page background (`--bg`) |
| `Color.Surface` | `#FFFFFF` | Cards, panels, inputs (`--surface`) |
| `Color.SurfaceSubtle` / `Color.Line` | `#E6ECEC` / `#D3DEDF` | Hairline separators & subtle fills |
| `Color.Text` / `Color.TextSecondary` | `#0F1F24` / `#52646A` | Ink & secondary labels (`>= 4.5:1` contrast) |
| `Color.Pay` / `Color.Success` / `Color.SuccessSoft` | `#16A34A` / `#15803D` / `#DCFCE7` | Pay button & positive status chips |
| `Color.Warning` / `Color.WarningSoft` | `#B45309` (text `#0F1F24`/`#92400E` on `#FEF3C7`, icon `#F59E0B`) / `#FEF3C7` | Low stock / expiring soon filled chips |
| `Color.Danger` / `Color.DangerSoft` | `#DC2626` / `#FEE2E2` | Out of stock / expired / clear bill / void |

## 2. Typography, Sizes & Radii (`Tokens.xaml`)

- **Font:** Bundled offline `IBM Plex Sans` (weights 400, 600, 700; Nirmala UI fallback for Sinhala/Tamil; `Tabular` numeral alignment on all money and counts).
- **Hard minimums:** **No text below `14 px`** anywhere (`FontSize.Tiny = 14`, `FontSize.Caption = 14`, `FontSize.Body = 16`, `FontSize.Nav = 18`, `FontSize.Title = 22`, `FontSize.PageTitle = 32`, stat numbers `44 px` bold, amount due `64 px` bold).
- **Targets:** `52 px` normal buttons, `48 px` compact/shortcut-bar buttons, `56 px` sidebar rows (`32 px` icons), `64 px` Home tile icons (`>= 150 px` tile height), `72 px` Home `New sale` CTA, `80 px` Billing `Pay` button, `80 px` Login PIN keys (`20 px` dots).
- **Three corner radii only:** `Radius.Small = 6` (chips, badges), `Radius.Control = 10` (buttons, inputs, sidebar pill), `Radius.Card = 14` (cards, dialogs, sheets), plus `999` pill where circular.
- **Hierarchy without borders:** Surface contrast (`#FFFFFF` cards on `#F3F6F6` page with ONE subtle shadow level `Shadow.Card`, removed in Lite mode) instead of thin grey borders around every small box.

## 3. Memorable Element per Screen
- **Login:** Oversized `80 px` round PIN keypad with subtle low-contrast vector paw print canvas + dark teal `#0F3D44` brand anchor.
- **Loading:** Centered crisp card with teal pulse icon and honest step progress (`< 300 ms`).
- **Home:** Prominent `72 px` teal **New sale** button + `44 px` hero numbers + 4 clean `64 px`-icon tiles (no scrolling at `1366x768`).
- **Billing:** `64 px` bold **Amount due** + `80 px` green **Pay (F12)** button inside a commanding `420–520 px` (`30%`) right bill panel, while sidebar auto-narrows to `80 px` on `< 1500 px` windows.
- **Past bills:** Clean split master-detail (`64 px` bill list on left + printable invoice preview & big Reprint / Edit bill / Return items buttons on right).

## 4. ASCII Wireframes (1366 x 768)

### A. Left Menu (`248 px` wide, `80 px` narrow; fits `768 px` with zero scroll)
```
+-----------------------------------+
| [Logo] VetPOS                     |
|-----------------------------------|
| Search                     Ctrl+K |
| Home                       Ctrl+0 | <-- #0F8B8D filled pill
| Billing                    Ctrl+1 |
| Stock in                   Ctrl+2 |
| Products                   Ctrl+3 |
| Reports                    Ctrl+4 |
| Labels                     Ctrl+8 |
| Bill editor                Ctrl+5 |
| Settings                   Ctrl+6 |
| AI Assistant               Ctrl+7 |
|-----------------------------------|
| [Bell (2)]   [JD] John Doe   [<]  | <-- single compact bottom row
+-----------------------------------+
```

### B. Home (`1366 x 768`, no outer vertical scroll)
```
+-------------------------------------------------------------------------+
| Home                                         [  NEW SALE  Ctrl+1  ] 72px|
| Tuesday, 01/12/2026                                                     |
|                                                                         |
| [ Sales today        ]  [ Bills today ]  [ Low stock items      ]       |
| [ Rs 0.00      44 px ]  [ 0     44 px ]  [ 3 (amber)      44 px ]       |
|                                                                         |
| [  64px Icon  ]  [  64px Icon  ]  [  64px Icon  ]  [  64px Icon  ]      |
| [  Stock in   ]  [  Products   ]  [   Reports   ]  [ Bill editor ]      |
|                                                                         |
| Needs attention                    Today                                |
| [ Low stock · 64px rows + chips ]  [ Held bills (compact list/action) ] |
| [ Expiring soon (filled chips)  ]  [ Last 5 bills · 56 px rows        ] |
+-------------------------------------------------------------------------+
```

### C. Billing (`1366 x 768`, auto narrow `80 px` menu; `420-520 px` / `30%` panel)
```
+------+-------------------------------------------+----------------------+
| 80px | [ Scan barcode / search (56px) ] [Ask AI] | Current bill         |
| menu |-------------------------------------------| Subtotal             |
|      | #  Item                  Price  Qty Total | Discounts            |
|      |-------------------------------------------|                      |
|      | 1  Product Name (20px)   [-] 1 [+]  Rs... | (flexible space)     |
|      |    barcode (14px)                         |                      |
|      |    (or clean barcode illustration empty)  | [ Amount due 64 px ] |
|      |                                           | [ PAY  Rs... 80 px ] |
|      |                                           | [Disc F6] [Hold F8]  |
|      | [Qty F3][Price F4][Disc F5][Del][F7][F10] | [Held F9] [New C+N]  |
+------+-------------------------------------------+----------------------+
```

## 5. Generic POS Template Critique & VetPOS-Specific Changes

Compared against a generic retail template:
1. **Removed all tiny dense grey boxes & sub-14px text:** Upgraded every chip/hint/table cell to `14 px+`, replaced 34 px link-style bottom keys with real `48 px` tactile buttons, and replaced plain grey stock text with colour-coded filled pills (`0 left` red, `2 left` amber, `Expires` amber, `Expired` red).
2. **Stopped Billing from feeling cramped:** Widened the payment/totals column from `300 px` to `30%` (`420–520 px`) and auto-collapsed the sidebar to `80 px` on Billing below `1500 px` width so cashiers at `1366x768` get maximum room for line items and huge numerals.
3. **Eliminated Home menu duplication & scrolling:** Removed the repeated full-nav grid on Home so it acts cleanly as a no-scroll attention + launch dashboard alongside the dark teal sidebar spine.
4. **Right-click menu decluttered (`v2`):** Removed duplicate on-screen buttons (`Pay`, `Discount`, `Hold`, `Held`, `New`) so right-click offers only the 8 high-speed non-button actions (plus 4 per-row edits) at generous `52 px` row height.
5. **Motion (`opacity` + `transform`, `120–180 ms`):** Added smooth page-switch and AI-drawer transitions (skipped automatically in Lite mode).

## 6. AI Everywhere, Multi-Action & Token Efficiency Plan

- **AI Spark Logo on every page:** Keep the persistent `"Ask AI · Ctrl+J"` header badge on every page AND the `56 px` `Ask AI` button next to Billing's scan box (logged in `DECISIONS.md` per explicit user direction).
- **Compound / multi-task reliability & lower tokens:**
  - Add `get_product_sales(product, from_date?, to_date?)` so product-specific sales queries (e.g., `"sale of vitamin b"`) run in one tool call.
  - Omit null JSON properties (`DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull`) and compact tool schemas so requests consume ~30–40% fewer tokens.
  - Support fuzzy typo-tolerant product resolution in `AssistantActions` (`vitaming v2` -> closest clear match) and allow `propose_add_stock` / multiple tool calls in a single user turn with a one-click **"Confirm all"** action in the AI UI.
