# STACK_NOTES.md (filled during Task 0)

## Home and shared navigation artboard

- Source baseline is commit `fa15981`. The app is C# / .NET 10 WPF with SQLite at `%LocalAppData%/VetPOS/vetpos.db` by default. The Home metrics use existing read-only queries. No shop database was opened or altered.
- The solution build and 219 automated tests passed. The Windows VM is locked, so before/after startup and memory figures and keyboard-only checks are pending.

## Loading screen archive

- C# / .NET 10 WPF with SQLite. Source snapshot: `/tmp/vetpos-before-loading-reference.tar.gz`. The loading design adds no database calls and uses the shop name already read for sign-in.
- The baseline launch attempt exited on macOS because the Windows Desktop runtime is unavailable. Windows before/after timings and memory measurements are pending.

## Advanced Bill editor

- Stack confirmed as C# / .NET 10 WPF with SQLite. Source snapshot: `/tmp/vetpos-before-editor-design-20261203.tar.gz`. The editor adds an optional field to receipt-design JSON. Saved designs without that field print a full-width line. No database migration is needed.
- Windows startup, RAM, CPU, keyboard and screenshots are pending because the Windows guest is at its sign-in screen. The macOS host lacks the Windows Desktop runtime.

## Design archive integration baseline

- Confirmed C# / .NET 10 and Windows WPF in the app project. SQLite uses `%LocalAppData%\VetPOS\vetpos.db` unless `VETPOS_DATA` overrides the folder.
- Source snapshot before edits: `/tmp/vetpos-before-zip-design-20261203.tar.gz`. No shop database was found in the workspace or the host’s default VetPOS directory.
- A baseline launch on macOS exited before startup because the Windows Desktop runtime is unavailable. Windows startup time, idle RAM and idle CPU could not be measured.

## System specification review (VetPOS 1.1.1)

- Current working-tree stack: C# on .NET 10, Windows WPF app, and SQLite through Entity Framework Core. SDK 10.0.404 and runtime 10.0.15 were used on macOS arm64. The default shop file is `%LocalAppData%\VetPOS\vetpos.db`. `VETPOS_DATA` can override the directory.
- Verification: solution build completed with zero warnings and errors. All 213 existing cross-platform tests passed in process, including data search and bill history thresholds.
- Windows startup time, idle RAM, billing RAM and idle CPU: unavailable. The app targets Windows and the guest management socket could not be accessed from this session. No active shop data was accessed.

## Prior implementation baseline

- Real language / framework: C# (`LangVersion: latest`) on **.NET 10** (`net10.0` for libraries/tests, `net10.0-windows` for the desktop app; SDK `10.0.404` on this machine, `Directory.Build.props` version `1.1.0`).
- Solution structure (`VetPos.slnx`):
  - `src/VetPos.Core` (`net10.0`) — domain entities, money/discounts/payments, FEFO, PIN hashing, `AppPaths`.
  - `src/VetPos.Data` (`net10.0`) — EF Core 10 (`Microsoft.EntityFrameworkCore.Sqlite` `10.0.15`), SQLite, migrations, services, backups.
  - `src/VetPos.Printing` (`net10.0`) — receipt design model, templates, renderer, validation (`ReceiptCheck`), ESC/POS encoder, barcodes.
  - `src/VetPos.AI` (`net10.0`) — OpenAI-compatible & Gemini AI client, tools, `ProductAssistant`, `ReceiptAssistant`.
  - `src/VetPos.App` (`net10.0-windows`) — WPF desktop application (`CommunityToolkit.Mvvm` `8.4.2`, `Microsoft.Extensions.Hosting` `10.0.15`, `Serilog` `4.4.0`, `QuestPDF` `2026.9.2`, `ClosedXML` `0.105.1`, `Velopack` `1.2.161`, `System.Speech` `10.0.15`).
  - `tests/` — `VetPos.Core.Tests`, `VetPos.Data.Tests`, `VetPos.Printing.Tests` (`xunit.v3` `4.0.3`).
- UI technology: **WPF** (`UseWPF=true`) with `CommunityToolkit.Mvvm`, custom `DesignSystem` XAML styles/tokens, IBM Plex Sans bundled fonts, and Fluent `ThemeMode`.
- Database engine and file path: **SQLite** (WAL mode via `PRAGMA journal_mode=WAL;`), managed by EF Core 10. File path on Windows: `%LocalAppData%\VetPOS\vetpos.db` (overridable via `VETPOS_DATA`; backups in `backups\`, logs in `logs\`, assets in `assets\`).
- Update mechanism: **Velopack** (`Velopack 1.2.161`), orchestrated in `Program.cs` (`SetAutoApplyOnStartup(false)`) and `src/VetPos.App/Infrastructure/UpdateService.cs` (GitHub releases or local/shared folder feed).
- Printer library: Custom **ESC/POS** encoder (`VetPos.Printing.EscPos`) sending raw bytes via Win32 `winspool.drv` (`RawPrinter`), TCP port 9100 (`TcpClient`), or text file (`PrinterMode.File`). PDF/Excel exports use `QuestPDF` and `ClosedXML`.
- Backup created before edits: `/Users/abdullahalhar/.gemini/antigravity/brain/55e3f933-aa49-45ee-a9a7-a36363453ed1/scratch/vetshop_backup_before.tar.gz` (note: `.git` branch creation was blocked by sandbox permissions on `.git/refs/heads`; working tree already contained uncommitted changes on `main`).
- Baseline build & tests (macOS `arm64`, .NET SDK `10.0.404`, runtime `10.0.15`):
  - `dotnet build VetPos.slnx --no-restore --disable-build-servers -m:1`: **0 warnings, 0 errors** (9.38 s).
  - `VetPos.Core.Tests`: **76/76 passed** (0.142 s).
  - `VetPos.Printing.Tests`: **17/17 passed** (0.112 s).
  - `VetPos.Data.Tests`: **107/107 passed** (3.150 s).
- "Before" numbers:
  - Note: `VetPos.App` targets `net10.0-windows` (`UseWPF=true`) and cannot execute on this macOS host (`README.md`: "The app builds on macOS/Linux too (for CI and tests) but only runs on Windows").
  - `cold start = N/A on macOS (measure on Windows target / StartupPreview CI)`
  - `idle RAM = N/A on macOS (measure on Windows target)`
  - `billing RAM = N/A on macOS (measure on Windows target)`
  - `idle CPU = N/A on macOS (measure on Windows target)`
- Task 7 performance optimizations applied:
  - **Lite mode (`Motion.LiteMode` + `ThemeManager.ApplyLiteMode` + `AppearanceSettings.LiteMode`):** Auto-activates via `SystemCheck.IsLowEndHardware()` when RAM <= 4 GB or logical processors <= 2, or via Settings -> Appearance (`Auto`, `On`, `Off`); disables animations and dynamically removes `Shadow.Card` and `Shadow.Sheet` drop-shadow effects (`Styles.Surfaces.xaml`, `Toasts.cs`, `BillEditorView.xaml`, `LabelsView.xaml`).
  - **Heavy page unloading (`ShellViewModel.ReleaseIfHeavy` & `BillEditorViewModel.Dispose`):** Releases `ReportsViewModel`, `LabelsViewModel`, `SettingsViewModel`, and clean `BillEditorViewModel` from the page cache when switching tabs, while keeping `HomeViewModel` and `BillingViewModel` (active cart).
  - **Release logging & SQLite/background tuning:** Release builds (`#if !DEBUG`) restrict file logging to `Warning+`, `5` files, `2 MB` each, `5 s` flush interval; `SqlitePragmaInterceptor` sets `synchronous=NORMAL`, `cache_size=-16000`, `temp_store=MEMORY`, `busy_timeout=5000`; composite indexes and `ListAsync` paging (`take`/`skip`) keep 10,000-product search under 100 ms and 50,000-bill paging under 300 ms in tests.
  - **Verified virtualization & async exports:** `ProductsView` and `ReportsView` tables use virtualized `ListBox` (`Recycling`); `ReportExporter` PDF/Excel generation runs inside `Task.Run`; `LogoService` resizes/freezes cached `BitmapImage` once; `UpdateService` checks on `DispatcherPriority.Background` and pauses during active payments/billing.
- "After" numbers:
  - Windows live WPF process metrics (`cold start`, `idle RAM`, `billing RAM`, `idle CPU`): N/A on macOS host (must be verified on target Windows 10/11 hardware).
  - Automated benchmark assertions in `VetPos.Data.Tests` (`Large_dataset_search_and_past_bills_meet_speed_targets` on 10,000 products / 50,000 bills): passed (`CatalogService.SearchAsync < 100 ms`, `SaleService.ListAsync(take: 50) < 300 ms`).
