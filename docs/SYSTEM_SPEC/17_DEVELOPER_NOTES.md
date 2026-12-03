# Developer notes

This report describes the current VetPOS 1.1.1 working tree, which contained existing uncommitted changes. No application code or shop data was edited for the specification. A project source backup was created before this review’s document generation. No active shop database was found in the Mac project or the checked host locations, and the Windows guest database was not accessed.

## Stack and navigation

- Language C#, SDK .NET 10.0.404 and runtime 10.0.15. The executable is a Windows WPF app with CommunityToolkit.Mvvm, Microsoft.Extensions.Hosting and Serilog. Core, Data, Printing and AI libraries target .NET 10.
- SQLite through Entity Framework Core. Default database path is `%LocalAppData%\VetPOS\vetpos.db`. `VETPOS_DATA` overrides the directory. Subdirectories include `backups`, `logs`, `assets` and, for file printing, `printed`. The schema has 21 application tables and one EF migration history table. WAL and integrity checks are part of the data lifecycle.
- `VetPos.slnx` brings together `src/VetPos.Core`, `src/VetPos.Data`, `src/VetPos.Printing`, `src/VetPos.AI` and `src/VetPos.App` plus Core, Data and Printing test projects. Version is from `Directory.Build.props`. Dependency versions live in `Directory.Packages.props`.
- `Program.cs` runs Velopack bootstrap with auto-apply on startup disabled. `App.xaml.cs` starts services and opens data. `RootViewModel` transitions among setup, sign-in, signed-in session and lock. `ShellViewModel` exposes role-filtered destinations and commands. `ShellView.xaml` binds each route to the corresponding feature. `MainWindow.xaml.cs` handles idle detection and the update-close sequence. Source paths per entry appear in `SCREEN_INVENTORY.csv`.
- Printing uses custom ESC/POS generation, raw Win32 spooler or TCP, with a local text-file mode. Labels use the Windows printing service. QuestPDF writes report PDF and ClosedXML writes XLSX. PINs use salted PBKDF2-SHA256. AI supports OpenAI-compatible and Gemini calls, uses a Windows-protected secret for the stored key and uses System.Speech for available speech support.
- `build/release.ps1`, `build/release.sh` and `.github/workflows/release.yml` build/package. Release executable is self-contained Windows x64 with ReadyToRun. Installer, portable package and update artifacts are generated; the installed app uses Velopack with a GitHub, web or local directory feed. Build/release mechanics are source-reviewed.
- Technical debt highlighted by review: report/rendering information can differ from stored sale data, some permissions are implemented in UI routing, some business exceptions are logged without a visible notice, and past-bill void and rebuild are separate operations.

## Build and runtime verification

`~/.dotnet/dotnet build VetPos.slnx --no-restore --disable-build-servers -m:1` completed on macOS arm64 with zero warnings and zero errors. The standard test command hit the host’s named-pipe sandbox restriction. Test project executables can be launched in process. The Windows desktop application cannot run natively on macOS and VirtualBox management failed to obtain its local IPC socket here. Windows startup timing, working-set memory and the requested keyboard-only walkthroughs are unmeasured.

Direct in-process tests passed 213/213: Core 76, Data 117 and Printing 20. The data suite passed its assertions for 10,000 products and 50,000 bills. Thresholds are under 100 ms for the service search and under 300 ms for a 50-bill page. The test does not emit separate passing durations. Billing suggestions add a 140 ms debounce for typing and the benchmark does not measure scanner-to-display or other end-to-end effects. Automatic backups use a background worker with no explicit payment deferral. The Windows keyboard coverage, printer, startup/RAM/CPU and 30-minute low-end runtime checks in the project test plan were not run.

### Business rule sources

| ID | Repository source files |
|---|---|
| B01 | `src/VetPos.Core/Pricing/Money.cs` |
| B02 | `src/VetPos.Core/Pricing/Money.cs`, `src/VetPos.Core/Pricing/CartCalculator.cs` |
| B03 | `src/VetPos.Core/Pricing/CartCalculator.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B04 | `src/VetPos.Core/Pricing/CartCalculator.cs` |
| B05 | `src/VetPos.Core/Pricing/Discount.cs`, `src/VetPos.Core/Pricing/CartCalculator.cs`, `src/VetPos.App/Features/Billing/DiscountDialog.cs` |
| B06 | `src/VetPos.Core/Pricing/CartCalculator.cs`, `src/VetPos.App/Features/Billing/DiscountDialog.cs`, `src/VetPos.App/Features/Billing/PaymentDialog.cs` |
| B07 | `src/VetPos.Core/Pricing/CartCalculator.cs`, `src/VetPos.Core/Pricing/Discount.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B08 | `src/VetPos.Core/Pricing/CartCalculator.cs` |
| B09 | `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B10 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Core/Settings/AppSettings.cs` |
| B11 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/CatalogService.cs` |
| B12 | `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B13 | `src/VetPos.Core/Stock/Fefo.cs` |
| B14 | `src/VetPos.Core/Stock/Fefo.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B15 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.Core/Stock/Fefo.cs` |
| B16 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Core/Stock/Fefo.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B17 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B18 | `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B19 | `src/VetPos.Core/Pricing/PaymentCalculator.cs`, `src/VetPos.App/Features/Billing/PaymentDialog.cs` |
| B20 | `src/VetPos.Core/Pricing/PaymentCalculator.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B21 | `src/VetPos.Core/Pricing/PaymentCalculator.cs`, `src/VetPos.App/Features/Billing/PaymentDialog.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B22 | `src/VetPos.Core/Pricing/PaymentCalculator.cs` |
| B23 | `src/VetPos.App/Features/Billing/PaymentDialog.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B24 | `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.Data/Services/Counters.cs` |
| B25 | `src/VetPos.Data/Services/SaleService.cs` |
| B26 | `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.Data/Migrations/20261113120003_ProtectHistory.cs` |
| B27 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B28 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/BillStore.cs`, `src/VetPos.App/Shell/MainWindow.xaml.cs` |
| B29 | `src/VetPos.Data/Services/BillStore.cs`, `src/VetPos.Core/Billing/BillCart.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B30 | `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.Data/Migrations/20261113120003_ProtectHistory.cs`, `src/VetPos.App/Features/Reports/ReportsViewModel.cs` |
| B31 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.App/Features/Billing/PastBillsDialog.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B32 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.App/Features/Billing/PastBillsDialog.cs` |
| B33 | `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.App/Features/Billing/PastBillsDialog.cs` |
| B34 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Configuration/EntityConfigurations.cs` |
| B35 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Configuration/EntityConfigurations.cs` |
| B36 | `src/VetPos.Data/Services/CatalogService.cs` |
| B37 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Core/Pricing/Money.cs` |
| B38 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.App/Features/Products/ProductsViewModel.cs` |
| B39 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.App/Features/StockEntry/StockEntryViewModel.cs`, `src/VetPos.App/Features/Labels/LabelsViewModel.cs` |
| B40 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Services/StockEntryService.cs` |
| B41 | `src/VetPos.Data/Services/StockEntryService.cs` |
| B42 | `src/VetPos.Data/Services/StockEntryService.cs`, `src/VetPos.App/Features/StockEntry/StockEntryViewModel.cs` |
| B43 | `src/VetPos.Data/Services/StockEntryService.cs`, `src/VetPos.Data/Services/Counters.cs` |
| B44 | `src/VetPos.Data/Services/StockEntryService.cs`, `src/VetPos.App/Features/StockEntry/StockEntryViewModel.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B45 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Services/StockEntryService.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B46 | `src/VetPos.Data/Services/StockEntryService.cs`, `src/VetPos.App/Features/Products/ProductsViewModel.cs` |
| B47 | `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Services/NotificationService.cs` |
| B48 | `src/VetPos.Core/Stock/Fefo.cs`, `src/VetPos.Data/Services/CatalogService.cs` |
| B49 | `src/VetPos.Data/Services/ShopClock.cs`, `src/VetPos.Data/Services/ReportService.cs` |
| B50 | `src/VetPos.Data/Services/ReportService.cs` |
| B51 | `src/VetPos.Data/Services/ReportService.cs` |
| B52 | `src/VetPos.Data/Services/ReportService.cs`, `src/VetPos.Core/Pricing/CartCalculator.cs` |
| B53 | `src/VetPos.Data/Services/ReportService.cs` |
| B54 | `src/VetPos.Data/Services/ReportService.cs` |
| B55 | `src/VetPos.Data/Services/ReportService.cs`, `src/VetPos.App/Features/Reports/ReportsViewModel.cs`, `src/VetPos.App/Features/Reports/ReportsView.xaml`, `src/VetPos.App/Shell/ShellViewModel.cs` |
| B56 | `src/VetPos.Data/Services/AuthService.cs`, `src/VetPos.Data/Configuration/EntityConfigurations.cs` |
| B57 | `src/VetPos.Core/Security/PinHasher.cs`, `src/VetPos.Data/Services/AuthService.cs` |
| B58 | `src/VetPos.Data/Services/AuthService.cs`, `src/VetPos.App/Shell/RootViewModel.cs`, `src/VetPos.App/Features/Start/StartViewModels.cs` |
| B59 | `src/VetPos.App/Shell/ShellViewModel.cs`, `src/VetPos.Core/Rules/Actor.cs` |
| B60 | `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.App/Shell/RootViewModel.cs`, `src/VetPos.App/Features/Start/StartViewModels.cs` |
| B61 | `src/VetPos.App/Infrastructure/PrintService.cs`, `src/VetPos.App/Features/Billing/BillingViewModel.cs` |
| B62 | `src/VetPos.Printing/ReceiptRenderer.cs`, `src/VetPos.Core/Pricing/CartCalculator.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B63 | `src/VetPos.Printing/ReceiptData.cs`, `src/VetPos.App/Infrastructure/PrintService.cs`, `src/VetPos.Printing/ReceiptRenderer.cs` |
| B64 | `src/VetPos.Printing/ReceiptCheck.cs`, `src/VetPos.Printing/ReceiptDesign.cs`, `src/VetPos.App/Features/BillEditor/BillEditorViewModel.cs` |
| B65 | `src/VetPos.App/Features/BillEditor/BillEditorViewModel.cs`, `src/VetPos.Data/Services/BillDesignHistoryService.cs` |
| B66 | `src/VetPos.App/Features/Labels/LabelsViewModel.cs`, `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Services/SaleService.cs` |
| B67 | `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.App/Infrastructure/BackgroundJobs.cs`, `src/VetPos.Data/Services/BackupService.cs`, `src/VetPos.App/Shell/MainWindow.xaml.cs` |
| B68 | `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.Data/Services/BackupService.cs` |
| B69 | `src/VetPos.Data/Services/NotificationService.cs`, `src/VetPos.App/Shell/ShellViewModel.cs` |
| B70 | `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.AI/AssistantService.cs`, `src/VetPos.AI/AssistantActions.cs`, `src/VetPos.App/Features/Assistant/AssistantViewModel.cs`, `src/VetPos.App/Features/BillEditor/BillEditorViewModel.cs` |
| B71 | `src/VetPos.Data/Services/AuthService.cs` |
| B72 | `docs/DATABASE.md`, `src/VetPos.Core/Settings/AppSettings.cs`, `src/VetPos.Data/Services/BackupService.cs` |
| B73 | `src/VetPos.App/Features/Billing/BillingViewModel.cs`, `src/VetPos.Data/Services/BillStore.cs`, `src/VetPos.Data/Services/SaleService.cs`, `src/VetPos.Data/Services/BackupService.cs` |
| B74 | `docs/TESTING.md`, `src/VetPos.Data/Services/CatalogService.cs`, `src/VetPos.Data/Services/SaleService.cs` |
### User-visible wording audit

Inspected fixed and interpolated strings across the application, its shared controls and validation/printing services, and functional text properties and formatting in views. Inspected dialogs assembled in C# and XAML, including the embedded Past bills data template. Excluded source-only identifiers, logging not exposed to users, internal AI requests and tool metadata, style values and personally entered data. Exact copies of visible text are exempt from the banned visual-word and technology-word audit wherever the choice of words itself is being documented. The review cannot enumerate generated AI responses, device and provider details, or stock Windows dialog labels for every OS language. The totals count unique displayed templates, not every variation of amounts, counts or dates.


### Literal file names and chooser filters

These user-facing strings are recorded here to keep technical filenames and extensions out of the designer material.

- `Excel file|*.xlsx`
- `info.txt`
- `VetPOS backup|*.db`
- `VetPOS receipt design|*.json`
- `vetpos-receipt-design.json`
