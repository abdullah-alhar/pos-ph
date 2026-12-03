using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using VetPos.App.DesignSystem;
using VetPos.App.DesignSystem.Controls;
using VetPos.App.Features.Assistant;
using VetPos.App.Features.BillEditor;
using VetPos.App.Features.Billing;
using VetPos.App.Features.Home;
using VetPos.App.Features.Products;
using VetPos.App.Features.Reports;
using VetPos.App.Features.Settings;
using VetPos.App.Features.StockEntry;
using VetPos.App.Infrastructure;
using VetPos.Core.Settings;
using VetPos.Data.Services;

namespace VetPos.App.Shell;

public sealed record NavItem(string Title, string Icon, string Shortcut, Type PageType, bool OwnerOnly = false, bool IsAi = false)
{
    public string ShortTitle => Title switch
    {
        "Bill editor" => "Receipt",
        "AI Assistant" => "AI",
        "Home" => "Home",
        _ => Title,
    };
}

public sealed record PaletteCommand(string Title, string Section, string? Shortcut, Func<Task> Run);

/// <summary>The signed-in frame: sidebar, current page, command palette, help and lock.</summary>
public sealed partial class ShellViewModel : ObservableObject
{
    private readonly IServiceProvider _services;
    private readonly ThemeManager _theme;
    private readonly SettingsService _settings;
    private readonly Ui _ui;
    private readonly Dictionary<Type, object> _pages = [];
    private readonly List<PaletteCommand> _commands = [];

    private readonly NotificationService _notifications;
    private readonly LogoService _logo;
    private readonly System.Windows.Threading.DispatcherTimer _noticeTimer = new() { Interval = TimeSpan.FromMinutes(3) };
    private bool _refreshingNotices;
    private bool _ended;

    public ShellViewModel(IServiceProvider services, ThemeManager theme, SettingsService settings, Ui ui, Session session, LogoService logo, NotificationService notifications, UpdateService updates)
    {
        Updates = updates;
        ui.AskAiRequested += OnAskAiRequested;
        _notifications = notifications;
        ShopLogo = logo.Load();
        _logo = logo;
        logo.Changed += OnLogoChanged;
        _noticeTimer.Tick += OnNoticeTimer;
        _services = services;
        _theme = theme;
        _settings = settings;
        _ui = ui;
        Session = session;
        var all = new NavItem[]
        {
            new("Home", "", "Ctrl+0", typeof(Features.Home.HomeViewModel)),
            new("Billing", "", "Ctrl+1", typeof(BillingViewModel)),
            new("Stock in", "", "Ctrl+2", typeof(StockEntryViewModel)),
            new("Products", "\uE719", "Ctrl+3", typeof(ProductsViewModel)),
            new("Labels", "\uE8EC", "Ctrl+8", typeof(Features.Labels.LabelsViewModel)),
            new("Reports", "", "Ctrl+4", typeof(ReportsViewModel)),
            new("Bill editor", "", "Ctrl+5", typeof(BillEditorViewModel), OwnerOnly: true),
            new("Settings", "", "Ctrl+6", typeof(SettingsViewModel), OwnerOnly: true),
            new("AI Assistant", "", "Ctrl+7", typeof(AssistantViewModel), IsAi: true),
        };
        Items = new ObservableCollection<NavItem>(all.Where(i => !i.OwnerOnly || session.IsOwner));
        BuildCommands();
    }

    public Session Session { get; }
    public ObservableCollection<NavItem> Items { get; }

    [ObservableProperty] private NavItem? _selected;
    [ObservableProperty] private System.Windows.Media.ImageSource? _shopLogo;
    [ObservableProperty] private bool _isNoticesOpen;
    [ObservableProperty] private bool _isAssistantOpen;
    [ObservableProperty] private int _noticeCount;

    public System.Collections.ObjectModel.ObservableCollection<Notice> Notices { get; } = [];

    /// <summary>The same assistant as the AI page, in a side panel on any page (Ctrl+J).</summary>
    public AssistantViewModel Assistant
    {
        get
        {
            var a = Page<AssistantViewModel>();
            if (!_linksHooked)
            {
                a.NavigateRequested += (_, target) => OpenTarget(target);
                // A change confirmed in the AI chat: reload the screen that is open so it shows at once.
                a.ChangesSaved += async (_, _) =>
                {
                    if (!_ended && CurrentPage is PageViewModel p and not AssistantViewModel) await _ui.Run(p.OnShownAsync);
                };
                _linksHooked = true;
            }
            a.SetScreenContext(ScreenKeyFor(CurrentPage), BuildScreenContext);
            return a;
        }
    }

    private bool _linksHooked;

    [ObservableProperty] private AssistantViewModel? _drawerAssistant;

    private async void OnAskAiRequested(object? sender, string? prefill) => await OpenAssistantAsync(prefill);

    private void OnLogoChanged(object? sender, EventArgs e) => ShopLogo = _logo.Load();

    private async void OnNoticeTimer(object? sender, EventArgs e)
    {
        _noticeTimer.Interval = TimeSpan.FromMinutes(3);
        await RefreshNoticesAsync();
    }

    public void EndSession()
    {
        _ended = true;
        _noticeTimer.Stop();
        _ui.AskAiRequested -= OnAskAiRequested;
        _logo.Changed -= OnLogoChanged;
        if (_pages.TryGetValue(typeof(AssistantViewModel), out var page) && page is AssistantViewModel assistant)
            assistant.ClearCommand.Execute(null);
        foreach (var cached in _pages.Values)
            if (cached is IDisposable d) d.Dispose();
        _pages.Clear();
    }

    partial void OnIsAssistantOpenChanged(bool value)
    {
        if (value) DrawerAssistant ??= Assistant;
        UpdateShowAiButton();
    }

    [ObservableProperty] private bool _showAiButton = true;

    public bool IsHomePage => CurrentPage is HomeViewModel;

    private void UpdateShowAiButton() => ShowAiButton = !IsAssistantOpen && CurrentPage is not (AssistantViewModel or HomeViewModel);

    private static string ScreenKeyFor(object? page) => page switch
    {
        BillingViewModel => "billing",
        ProductsViewModel => "products",
        StockEntryViewModel => "stock",
        ReportsViewModel => "reports",
        BillEditorViewModel => "receipt",
        Features.Labels.LabelsViewModel => "labels",
        SettingsViewModel => "settings",
        AssistantViewModel => "assistant",
        _ => "home",
    };

    private string BuildScreenContext()
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        var sb = new System.Text.StringBuilder();
        switch (CurrentPage)
        {
            case BillingViewModel b:
                sb.AppendLine(ci, $"Screen: Billing ({b.CountText}, total Rs {VetPos.Core.Pricing.Money.Format(b.Totals.Total)})");
                if (!string.IsNullOrWhiteSpace(b.CustomerName)) sb.AppendLine($"Customer: {b.CustomerName} {b.CustomerPhone}".Trim());
                if (!string.IsNullOrWhiteSpace(b.BillNote)) sb.AppendLine(ci, $"Note: {b.BillNote}");
                if (b.HasLines)
                {
                    sb.AppendLine("Current cart items:");
                    foreach (var l in b.Lines.Take(15))
                        sb.AppendLine(ci, $"- {l.Name} x{l.Qty} @ Rs {VetPos.Core.Pricing.Money.Format(l.UnitPrice)} = Rs {VetPos.Core.Pricing.Money.Format(l.Total)}");
                }
                else if (b.LastSale is { } ls)
                {
                    sb.AppendLine(ci, $"Just completed Bill #{ls.Number}, total Rs {VetPos.Core.Pricing.Money.Format(ls.Total)}");
                }
                break;
            case ProductsViewModel p:
                sb.AppendLine(ci, $"Screen: Products (filter: {p.Filter}, search: \"{p.Search}\")");
                if (p.Selected is { } sel) sb.AppendLine(ci, $"Selected product: {sel.Name}, stock {sel.StockQty}, price Rs {VetPos.Core.Pricing.Money.Format(sel.SellingPrice)}");
                if (p.Editor is { } ed) sb.AppendLine(ci, $"Editing product: {ed.Title}");
                break;
            case StockEntryViewModel s:
                sb.AppendLine(ci, $"Screen: Stock entry (supplier: {s.Supplier?.Name ?? "none"}, invoice: \"{s.InvoiceNo}\", lines: {s.Lines.Count}, units: {s.Units})");
                break;
            case ReportsViewModel r:
                sb.AppendLine(ci, $"Screen: Reports (section: {r.Section}, range: {r.From:yyyy-MM-dd} to {r.To:yyyy-MM-dd})");
                if (r.Bill is { } rb) sb.AppendLine(ci, $"Viewing Bill #{rb.Number} (total Rs {VetPos.Core.Pricing.Money.Format(rb.Total)})");
                break;
            case BillEditorViewModel be:
                sb.AppendLine(ci, $"Screen: Bill editor (paper: {(be.Narrow ? "58mm" : "80mm")}, layers: {be.Pieces.Count}, unsaved changes: {be.IsDirty})");
                break;
            case SettingsViewModel st:
                sb.AppendLine(ci, $"Screen: Settings (tab: {st.Section})");
                break;
            case Features.Labels.LabelsViewModel:
                sb.AppendLine("Screen: Labels (barcode label printing)");
                break;
            default:
                sb.AppendLine("Screen: Home overview");
                break;
        }
        return sb.ToString().Trim();
    }

    public async Task OpenLowStockProductAsync(int productId)
    {
        Go<ProductsViewModel>();
        var vm = Page<ProductsViewModel>();
        vm.Filter = ProductFilter.LowStock;
        await vm.OpenAsync(productId);
    }

    public async Task OpenHeldBillAsync(int heldId)
    {
        Go<BillingViewModel>();
        await Page<BillingViewModel>().RecallHeldAsync(heldId);
    }

    public void OpenPastBill(int billNumber)
    {
        Go<ReportsViewModel>();
        var vm = Page<ReportsViewModel>();
        vm.BillSearch = billNumber.ToString(System.Globalization.CultureInfo.InvariantCulture);
        vm.Section = ReportSection.Bills;
    }

    /// <summary>Opens a screen named by the AI ("products:low", "reports:profit" …).</summary>
    public void OpenTarget(string target)
    {
        switch (target)
        {
            case "billing": Go<BillingViewModel>(); break;
            case "home": Go<HomeViewModel>(); break;
            case "labels": Go<Features.Labels.LabelsViewModel>(); break;
            case "receipt" when Session.IsOwner: IsAssistantOpen = false; Go<BillEditorViewModel>(); break;
            case "reports:bills": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Bills; break;
            case "reports:expiry": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.LowStockExpiry; break;
            case "products": Go<ProductsViewModel>(); Page<ProductsViewModel>().Filter = ProductFilter.All; break;
            case "products:low": Go<ProductsViewModel>(); Page<ProductsViewModel>().Filter = ProductFilter.LowStock; break;
            case "stock": Go<StockEntryViewModel>(); break;
            case "reports:today": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Today; break;
            case "reports:sales": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Sales; break;
            case "reports:stock": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Stock; break;
            case "reports:changes": Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Changes; break;
            case "reports:profit" when Session.IsOwner: Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Profit; break;
            case "settings:shop" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Shop; break;
            case "settings:billing" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Billing; break;
            case "settings:printer" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Printer; break;
            case "settings:backups" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Backups; break;
            case "settings:appearance" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Appearance; break;
            case "settings:ai" when Session.IsOwner: IsAssistantOpen = false; Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.AI; break;
        }
    }

    public async Task RefreshNoticesAsync()
    {
        if (_ended || !Session.IsSignedIn || _refreshingNotices) return;
        _refreshingNotices = true;
        var actor = Session.Actor;
        try
        {
            var list = await Task.Run(() => _notifications.ListAsync(actor));
            if (_ended) return;
            Notices.Clear();
            foreach (var n in list) Notices.Add(n);
            NoticeCount = list.Count(n => n.Level != NoticeLevel.Info);
        }
        catch (Exception ex)
        {
            Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(_ui.Logger, ex, "Could not work out the notifications");
        }
        finally
        {
            _refreshingNotices = false;
        }
    }

    [RelayCommand]
    private async Task ToggleNotices()
    {
        IsUserMenuOpen = false;
        IsAssistantOpen = false;
        IsNoticesOpen = !IsNoticesOpen;
        if (IsNoticesOpen) await RefreshNoticesAsync();
    }

    [RelayCommand]
    private async Task OpenNotice(Notice? notice)
    {
        IsNoticesOpen = false;
        switch (notice?.Target)
        {
            case NoticeTarget.LowStock: Go<ProductsViewModel>(); Page<ProductsViewModel>().Filter = ProductFilter.LowStock; break;
            case NoticeTarget.Backups when Session.IsOwner: Go<SettingsViewModel>(); Page<SettingsViewModel>().Section = SettingsSection.Backups; break;
            case NoticeTarget.HeldBills: Go<BillingViewModel>(); await Page<BillingViewModel>().RecallCommand.ExecuteAsync(null); break;
            case NoticeTarget.Changes: Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Changes; break;
        }
    }

    /// <summary>Opens the AI drawer (from any screen), with text already typed when given.</summary>
    public async Task OpenAssistantAsync(string? prefill)
    {
        IsUserMenuOpen = false;
        IsNoticesOpen = false;
        IsAssistantOpen = true;
        if (!string.IsNullOrEmpty(prefill)) Assistant.Input = prefill;
        await _ui.Run(Assistant.OnShownAsync);
        Assistant.RequestFocus();
    }

    /// <summary>Double-click anywhere outside the AI drawer closes it.</summary>
    public void CloseAssistant() => IsAssistantOpen = false;

    [RelayCommand]
    private async Task ToggleAssistant()
    {
        IsUserMenuOpen = false;
        IsNoticesOpen = false;
        IsAssistantOpen = !IsAssistantOpen;
        if (IsAssistantOpen) await _ui.Run(Assistant.OnShownAsync);
    }
    [ObservableProperty] private object? _currentPage;
    [ObservableProperty] private bool _collapsed;
    [ObservableProperty] private bool _isPaletteOpen;
    [ObservableProperty] private bool _isHelpOpen;
    [ObservableProperty] private bool _isUserMenuOpen;
    [ObservableProperty] private string _paletteText = "";
    [ObservableProperty] private PaletteCommand? _paletteSelected;

    public ObservableCollection<PaletteCommand> PaletteResults { get; } = [];

    public event EventHandler? LockRequested;
    public event EventHandler? LogoutRequested;

    /// <summary>New versions: found and downloaded in the background; the card shows when one is ready.</summary>
    public UpdateService Updates { get; }

    [RelayCommand]
    private Task RestartToUpdate() => _ui.Run(async () =>
    {
        var actor = Session.Actor;
        await SaveCurrentDraftAsync(requireSuccess: true);
        if (Session.IsSignedIn && Session.Actor == actor) await Updates.RestartNowAsync(actor);
    });

    public Task SaveCurrentDraftAsync(bool requireSuccess = false) =>
        _pages.TryGetValue(typeof(BillingViewModel), out var page) && page is BillingViewModel billing
            ? billing.SaveDraftNowAsync(requireSuccess)
            : Task.CompletedTask;

    [RelayCommand]
    private void UpdateLater()
    {
        Updates.Dismissed = true;
        _ui.Toasts.Show("The update installs by itself the next time VetPOS closes.", DesignSystem.Controls.ToastKind.Info);
    }

    private bool _preferredCollapsed;
    private double _windowWidth = 1366;

    public void SetWindowWidth(double width)
    {
        if (width <= 0) return;
        _windowWidth = width;
        ApplySidebarForPage(CurrentPage);
    }

    private void ApplySidebarForPage(object? page)
    {
        Collapsed = page is BillingViewModel && _windowWidth < 1500 ? true : _preferredCollapsed;
    }

    public async Task StartAsync()
    {
        _preferredCollapsed = !(await _settings.GetAsync<AppearanceSettings>(AppearanceSettings.Key)).SidebarExpanded;
        Collapsed = _preferredCollapsed;
        // Home is Items[0]; wire card & list actions → navigation before selecting it
        var homeVm = Page<Features.Home.HomeViewModel>();
        homeVm.CardActivated += (_, item) => Selected = item;
        homeVm.TargetRequested += async (_, target) =>
        {
            switch (target)
            {
                case "billing:held" or "billing:past" or "billing:customer":
                    Go<BillingViewModel>();
                    var billing = Page<BillingViewModel>();
                    if (!await PageReady || !ReferenceEquals(CurrentPage, billing)) break;
                    var action = target switch
                    {
                        "billing:held" => billing.RecallCommand,
                        "billing:past" => billing.PastBillsCommand,
                        _ => billing.AddCustomerCommand
                    };
                    if (action.CanExecute(null)) await action.ExecuteAsync(null);
                    break;
                case "home:lock":
                    Lock();
                    break;
                default:
                    OpenTarget(target);
                    break;
            }
        };
        homeVm.LowStockProductRequested += async (_, id) => await OpenLowStockProductAsync(id);
        homeVm.PastBillRequested += (_, billNo) => OpenPastBill(billNo);
        Selected = Items[0]; // lands on Home
        _noticeTimer.Interval = TimeSpan.FromSeconds(30);
        _noticeTimer.Start();
    }

    public T Page<T>() where T : class => (T)PageFor(typeof(T));

    private object PageFor(Type type)
    {
        if (!_pages.TryGetValue(type, out var page)) _pages[type] = page = _services.GetRequiredService(type);
        return page;
    }

    internal Task<bool> PageReady { get; private set; } = Task.FromResult(true);

    partial void OnSelectedChanged(NavItem? value)
    {
        if (value is null) return;
        var previous = CurrentPage;
        var page = value.PageType == typeof(AssistantViewModel) ? Assistant : PageFor(value.PageType);
        CurrentPage = page;
        OnPropertyChanged(nameof(IsHomePage));
        ApplySidebarForPage(page);
        UpdateShowAiButton();
        if (_pages.TryGetValue(typeof(AssistantViewModel), out var cachedAi) && cachedAi is AssistantViewModel aiVm)
            aiVm.SetScreenContext(ScreenKeyFor(page), BuildScreenContext);
        if (previous is not null && !ReferenceEquals(previous, page))
            ReleaseIfHeavy(previous);
        PageReady = page is PageViewModel p ? _ui.Run(p.OnShownAsync) : Task.FromResult(true);
    }

    private void ReleaseIfHeavy(object previous)
    {
        var release = previous switch
        {
            ReportsViewModel => true,
            Features.Labels.LabelsViewModel => true,
            SettingsViewModel => true,
            BillEditorViewModel be when !be.IsDirty => true,
            _ => false,
        };
        if (!release) return;
        _pages.Remove(previous.GetType());
        if (previous is IDisposable d) d.Dispose();
    }

    [RelayCommand]
    private void Navigate(string shortcut)
    {
        var item = Items.FirstOrDefault(i => i.Shortcut == shortcut);
        if (item is not null) Selected = item;
    }

    public void Go<T>() => Selected = Items.FirstOrDefault(i => i.PageType == typeof(T)) ?? Selected;

    /// <summary>Go to the Home page from any page (sidebar button or Ctrl+0).</summary>
    [RelayCommand]
    private void GoHome() => Go<Features.Home.HomeViewModel>();

    [RelayCommand]
    private async Task ToggleSidebar()
    {
        Collapsed = !Collapsed;
        _preferredCollapsed = Collapsed;
        var current = await _settings.GetAsync<AppearanceSettings>(AppearanceSettings.Key);
        await _ui.Run(() => _settings.SaveAsync(AppearanceSettings.Key, current with { SidebarExpanded = !Collapsed }, Session.Actor));
    }

    [RelayCommand]
    private void Lock()
    {
        IsUserMenuOpen = false;
        IsPaletteOpen = false;
        LockRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Logout()
    {
        IsUserMenuOpen = false;
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void ToggleUserMenu() => IsUserMenuOpen = !IsUserMenuOpen;

    [RelayCommand]
    private void ShowHelp()
    {
        IsPaletteOpen = false;
        IsUserMenuOpen = false;
        IsHelpOpen = !IsHelpOpen;
    }

    [RelayCommand]
    private async Task ChangePin()
    {
        IsUserMenuOpen = false;
        await _ui.Run(async () =>
        {
            var sheet = new DialogSheet(_ui.Dialogs, "Change my PIN", "Your PIN is 4 to 8 digits. Nobody else can see it.", 380);
            var current = sheet.Field("Current PIN", DialogSheet.PinInput());
            var next = sheet.Field("New PIN", DialogSheet.PinInput());
            var again = sheet.Field("New PIN again", DialogSheet.PinInput());
            current.Loaded += (_, _) => current.Focus();
            var auth = _services.GetRequiredService<AuthService>();
            sheet.Buttons("Change PIN", async () =>
            {
                if (next.Password != again.Password) { sheet.ShowError("The new PINs are not the same.", again); return; }
                try
                {
                    await auth.ChangeOwnPinAsync(Session.Actor.Id, current.Password, next.Password);
                    sheet.Close(true);
                    _ui.Toasts.Show("Your PIN is changed.");
                }
                catch (Core.Rules.PosException ex)
                {
                    sheet.ShowError(ex.Message);
                }
            });
            await _ui.Dialogs.ShowAsync(sheet);
        });
    }

    // ───────── Command palette (Ctrl+K) ─────────

    private void BuildCommands()
    {
        foreach (var item in Items)
            _commands.Add(new PaletteCommand($"Go to {item.Title}", "Pages", item.Shortcut, () => { Selected = item; return Task.CompletedTask; }));
        _commands.Add(new("New bill", "Billing", "Ctrl+N", () => { Go<BillingViewModel>(); return Page<BillingViewModel>().NewBillCommand.ExecuteAsync(null); }));
        _commands.Add(new("Recall a held bill", "Billing", "F9", () => { Go<BillingViewModel>(); return Page<BillingViewModel>().RecallCommand.ExecuteAsync(null); }));
        _commands.Add(new("Past bills: print again or change", "Billing", "F7", () => { Go<BillingViewModel>(); return Page<BillingViewModel>().PastBillsCommand.ExecuteAsync(null); }));
        _commands.Add(new("Reprint the last bill", "Billing", "F10", () => Page<BillingViewModel>().ReprintLastCommand.ExecuteAsync(null)));
        _commands.Add(new("Find a bill / reprint / void", "Reports", null, () => { Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Bills; return Task.CompletedTask; }));
        _commands.Add(new("Low stock list", "Products", null, () => { Go<ProductsViewModel>(); Page<ProductsViewModel>().Filter = ProductFilter.LowStock; return Task.CompletedTask; }));
        _commands.Add(new("Add a product", "Products", null, () => { Go<ProductsViewModel>(); return Page<ProductsViewModel>().NewProductCommand.ExecuteAsync(null); }));
        _commands.Add(new("Today's sales", "Reports", null, () => { Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Today; return Task.CompletedTask; }));
        if (Session.IsOwner)
        {
            _commands.Add(new("Backup now", "Settings", null, () => _ui.Run(async () =>
            {
                var b = await _services.GetRequiredService<BackupService>().CreateAsync(Core.Domain.BackupKind.Manual, Session.Actor);
                _ui.Toasts.Show($"Backup saved: {b.FileName}");
            })));
            _commands.Add(new("Profit report", "Reports", null, () => { Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Profit; return Task.CompletedTask; }));
        }
        _commands.Add(new("Ask the AI assistant", "App", "Ctrl+J", () => ToggleAssistantCommand.ExecuteAsync(null)));
        _commands.Add(new("Notifications", "App", null, () => ToggleNoticesCommand.ExecuteAsync(null)));
        _commands.Add(new("Print barcode labels", "Products", "Ctrl+8", () => { Go<Features.Labels.LabelsViewModel>(); return Task.CompletedTask; }));
        if (Session.IsOwner) _commands.Add(new("Activity log", "Reports", null, () => { Go<ReportsViewModel>(); Page<ReportsViewModel>().Section = ReportSection.Activity; return Task.CompletedTask; }));
        _commands.Add(new("Go to Home", "Pages", "Ctrl+0", () => { GoHomeCommand.Execute(null); return Task.CompletedTask; }));
        _commands.Add(new("Keyboard shortcuts", "App", "F1", () => { ShowHelp(); return Task.CompletedTask; }));
        _commands.Add(new("Change my PIN", "App", null, () => ChangePinCommand.ExecuteAsync(null)));
        _commands.Add(new("Lock screen", "App", "Ctrl+L", () => { Lock(); return Task.CompletedTask; }));
        _commands.Add(new("Log out", "App", "Ctrl+Shift+L", () => { Logout(); return Task.CompletedTask; }));
    }

    [RelayCommand]
    private void OpenPalette()
    {
        IsHelpOpen = false;
        IsUserMenuOpen = false;
        PaletteText = "";
        FilterPalette();
        IsPaletteOpen = true;
    }

    partial void OnPaletteTextChanged(string value) => FilterPalette();

    private void FilterPalette()
    {
        var words = PaletteText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        PaletteResults.Clear();
        foreach (var c in _commands.Where(c => words.All(w => c.Title.Contains(w, StringComparison.OrdinalIgnoreCase) || c.Section.Contains(w, StringComparison.OrdinalIgnoreCase))))
            PaletteResults.Add(c);
        PaletteSelected = PaletteResults.FirstOrDefault();
    }

    public void MovePalette(int delta)
    {
        if (PaletteResults.Count == 0) return;
        var i = PaletteSelected is null ? 0 : PaletteResults.IndexOf(PaletteSelected);
        PaletteSelected = PaletteResults[(i + delta + PaletteResults.Count) % PaletteResults.Count];
    }

    [RelayCommand]
    private async Task RunPalette(PaletteCommand? command)
    {
        command ??= PaletteSelected;
        IsPaletteOpen = false;
        if (command is not null) await _ui.Run(command.Run);
    }

    [RelayCommand]
    private void CloseOverlays()
    {
        IsPaletteOpen = false;
        IsHelpOpen = false;
        IsUserMenuOpen = false;
        IsNoticesOpen = false;
    }

    /// <summary>All shortcuts, for the F1 help panel (sourced from Infrastructure/Shortcuts.cs).</summary>
    public static IReadOnlyList<ShortcutGroup> Help => Shortcuts.AllGroups;
}
