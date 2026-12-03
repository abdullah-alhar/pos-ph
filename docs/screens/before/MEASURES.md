# Before Round 2 Measurements (R0)

Host environment is **macOS arm64** (`VetPos.App` targets `net10.0-windows` with `UseWPF=true`), so interactive desktop screenshots cannot be captured locally. Per `PROMPT_ROUND2.md` ("If you cannot take screenshots, measure sizes and list them"), exact UI dimensions and colours were measured directly from the WPF XAML tokens and views before Round 2 changes.

## Measured Sizes vs Round 2 Targets (1366 x 768 baseline)

| Element | Before (Round 1) | Round 2 Target (`vetpos-pos-design` / `vetpos-billing-screen`) |
|---|---|---|
| Sidebar background | `#FFFFFF` (`Color.Sidebar`) | `#0F3D44` dark teal (`Brush.Sidebar`) with white labels & `#0F8B8D` pill |
| Sidebar row height / icon | `52 px` min row / `28 px` icon / `15 px` label | **`56 px`** row / **`32 px`** icon / `18 px` label (narrow: `80 px`) |
| Minimum font size | `12 px` (`FontSize.Tiny`, `KeyCap.Text`), `13 px` (`FontSize.Caption`, `Button.Small`) | **`14 px`** minimum everywhere (including chips & hints) |
| Normal / small buttons | `42 px` (`Height.Control`), `36 px` (`Height.ControlSmall`), `34 px` Billing shortcut strip | **`52 px`** normal buttons, **`48 px`** compact/bar buttons (`>= 48 px` touch target) |
| Screen titles | `28 px` (`FontSize.PageTitle`) | **`32 px`** bold |
| Home `New sale` button | `64 px` high | **`72 px`** high, `36 px` icon (`vetpos-pos-design` wireframe) |
| Home hero stat numbers | `30 px` bold | **`44 px`** bold |
| Home quick tiles | Repeated full nav list in `120 px` cards inside outer `ScrollViewer` (scrolls at 768 px) | **4 big tiles** (`Stock in`, `Products`, `Reports`, `Bill editor`) with **`64 px`** icons, label only, **no scroll at 1366x768** |
| Billing right panel width | **`300 px`** fixed (`ColumnDefinition Width="300"`) | **`30%`** width (`MinWidth="420"`, `MaxWidth="520"`, `440 px` @ 1366) |
| Billing amount due / Pay | `44 px` total / `72 px` Pay / `2x2` `36 px` buttons | **`64 px`** bold amount due / **`80 px`** green Pay (`F12`) / `2x2` **`56 px`** buttons |
| Billing scan box & AI button | `42 px` search height, no AI button beside scan box | **`56 px`** scan box + **`56 px`** beside-scan `Ask AI` button |
| Billing item rows | `64 px` row, `28 px` `-`/`+` buttons, `17 px` price | `64 px` row, **`20 px`** bold name, `14 px` barcode, **`44 px`** `-`/`+` buttons |
| Billing bottom bar | Subtle buttons `MinHeight="34"`, `FontSize="13"` | Real **`48 px`** buttons with icon + label + `14 px` key chip |
| Billing right-click menu | 16 empty-space items / 7 row items (`44 px` rows, `20 px` icons, `15 px` text, duplicates right-panel actions) | **`340 px`** wide, **`52 px`** rows, **`28 px`** icons, **`18 px`** text, **`14 px`** chips; **8** empty options (3 groups) + **4** item options |
| Login PIN keys & dots | `76 px` keys, `50 px` dot box, `Brush.Brand = #174B4D` | **`80 px`** PIN keys, **`20 px`** PIN dots, `Brush.Brand = #0F3D44` |
| Corner radii | Mixed (`3, 4, 6, 7, 8, 10, 12, 14, 16, 18`) | Strictly unified to 3 levels (`6 px` small/chips, `10 px` controls/inputs, `14 px` cards/sheets) + `999 px` pill |
| Page background / text | `#F2F5F5` / `#15292F` / `#4E626B` | `#F3F6F6` / `#0F1F24` / `#52646A` |
| Motion | Animations only on splash & dialogs; no page transitions or AI drawer slide | `120–180 ms` `opacity` + `transform` on page switches, AI drawer, and controls (disabled in Lite mode) |
