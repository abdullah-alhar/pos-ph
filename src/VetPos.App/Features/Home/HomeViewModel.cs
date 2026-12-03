using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VetPos.App.Infrastructure;
using VetPos.App.Shell;
using VetPos.Data.Services;

namespace VetPos.App.Features.Home;

public sealed partial class HomeViewModel(
    Ui ui,
    ReportService reports,
    CatalogService catalog,
    SaleService sales,
    BillStore bills,
    ShopClock clock)
    : PageViewModel(ui)
{
    public string TodayText => clock.Today.ToString("dddd, dd/MM/yyyy", CultureInfo.InvariantCulture);

    public string Greeting
    {
        get
        {
            var greeting = clock.LocalNow.Hour switch
            {
                < 12 => "Good morning",
                < 17 => "Good afternoon",
                _ => "Good evening"
            };
            var name = Ui.Session.User?.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            return string.IsNullOrEmpty(name) ? greeting : $"{greeting}, {name}";
        }
    }

    [ObservableProperty] private int? _heldCount;
    [ObservableProperty] private string? _billsToday;
    [ObservableProperty] private string? _salesToday;
    [ObservableProperty] private string? _lowStock;
    [ObservableProperty] private int _lowStockCount;

    public ObservableCollection<ProductRow> LowStockItems { get; } = [];
    public ObservableCollection<ExpiryRow> ExpiringItems { get; } = [];
    public ObservableCollection<BillRow> RecentBills { get; } = [];

    public bool HasLowStockItems => LowStockItems.Count > 0;
    public bool HasExpiringItems => ExpiringItems.Count > 0;
    public bool HasRecentBills => RecentBills.Count > 0;

    public override async Task OnShownAsync()
    {
        if (IsBusy) return;
        OnPropertyChanged(nameof(TodayText));
        OnPropertyChanged(nameof(Greeting));
        await LoadAsync(async () =>
        {
            var today = clock.Today;
            var result = await Task.Run(async () =>
            {
                var overview = await reports.OverviewAsync(today);
                var lowAll = await catalog.LowStockAsync();
                var expiring = await catalog.ExpiringAsync(30);
                var heldCount = await bills.HeldCountAsync();
                var recent = await sales.ListAsync(today.AddDays(-7), today, take: 5);
                return (
                    overview.Bills,
                    overview.Sales,
                    LowCount: lowAll.Count,
                    LowList: lowAll.Take(5).ToList(),
                    ExpiringList: expiring.Take(5).ToList(),
                    HeldCount: heldCount,
                    RecentList: recent.Take(5).ToList());
            });

            BillsToday = result.Bills.ToString(CultureInfo.CurrentCulture);
            SalesToday = $"Rs {result.Sales:N2}";
            LowStockCount = result.LowCount;
            LowStock = result.LowCount.ToString(CultureInfo.CurrentCulture);

            LowStockItems.Clear();
            foreach (var r in result.LowList) LowStockItems.Add(r);

            ExpiringItems.Clear();
            foreach (var r in result.ExpiringList) ExpiringItems.Add(r);

            HeldCount = result.HeldCount;

            RecentBills.Clear();
            foreach (var r in result.RecentList) RecentBills.Add(r);

            OnPropertyChanged(nameof(HasLowStockItems));
            OnPropertyChanged(nameof(HasExpiringItems));
            OnPropertyChanged(nameof(HasRecentBills));
        });
    }

    public event EventHandler<NavItem>? CardActivated;
    public event EventHandler<string>? TargetRequested;
    public event EventHandler<int>? LowStockProductRequested;
    public event EventHandler<int>? PastBillRequested;

    [RelayCommand]
    private void Open(NavItem item) => CardActivated?.Invoke(this, item);

    [RelayCommand]
    private void OpenTarget(string target) => TargetRequested?.Invoke(this, target);

    [RelayCommand]
    private void OpenLowStockProduct(ProductRow? row)
    {
        if (row is not null) LowStockProductRequested?.Invoke(this, row.Id);
    }

    [RelayCommand]
    private void OpenExpiryAlerts() => TargetRequested?.Invoke(this, "reports:expiry");

    [RelayCommand]
    private void OpenRecentBill(BillRow? row)
    {
        if (row is not null) PastBillRequested?.Invoke(this, row.Number);
    }
}
