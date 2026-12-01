using VetPos.Core.Billing;
using VetPos.Core.Domain;
using VetPos.Core.Pricing;
using VetPos.Core.Rules;
using VetPos.Data.Services;

namespace VetPos.Data.Tests;

public class ReportAndBackupTests
{
    [Fact]
    public async Task Daily_summary_profit_and_change_log()
    {
        var (test, owner, cashier, sup, cat) = await Shop.OpenAsync();
        await using var _ = test;
        var p = await Shop.ProductAsync(test, owner, cat, "Kitten 2 kg", 5000m);
        await Shop.ReceiveAsync(test, owner, sup, new ReceiptLineInput(p, 10, 4000m, 5000m, "K", Shop.Today.AddDays(200)));
        await Shop.SellAsync(test, cashier, new BillCart(Guid.NewGuid(), [Shop.Line(p, 2, 5000m)], new Discount(DiscountType.Amount, 500m)));
        await test.Get<SaleService>().CheckoutAsync(new CheckoutRequest(new BillCart(Guid.NewGuid(), [Shop.Line(p, 1, 4800m, listPrice: 5000m)], null),
            [new PaymentInput(PaymentMethod.Card, 4800m, "1234")]), owner);

        var reports = test.Get<ReportService>();
        var s = await reports.SummaryAsync(Shop.Today, Shop.Today);
        Assert.Equal(2, s.Bills);
        Assert.Equal(14300m, s.Sales);
        Assert.Equal(12000m, s.Cost);
        Assert.Equal(2300m, s.Profit);
        Assert.Equal(500m, s.Discounts); // a price change is not a discount
        Assert.Equal(["Cash", "Card"], s.ByPayment.Select(b => b.Label));
        Assert.Equal(2, s.ByCashier.Count);

        var product = Assert.Single(await reports.ByProductAsync(Shop.Today, Shop.Today));
        Assert.Equal(3, product.Units);
        Assert.Equal(2300m, product.Profit);

        var stock = Assert.Single(await reports.StockAsync());
        Assert.Equal(7, stock.Qty);
        Assert.Equal(28000m, stock.ValueAtCost);

        var changes = await reports.ChangesAsync(Shop.Today, Shop.Today);
        Assert.Contains(changes, c => c.Action == "Price changed on bill" && c.User == "Shop Owner");
        Assert.Contains(changes, c => c.Action == "Bill discount" && c.User == "Nimal");
    }

    [Fact]
    public async Task Daily_product_filter_totals_match_the_hourly_chart_on_a_mixed_bill()
    {
        var (test, owner, cashier, supplier, category) = await Shop.OpenAsync();
        await using var _ = test;
        var food = await Shop.ProductAsync(test, owner, category, "Pet food", 800m);
        var treats = await Shop.ProductAsync(test, owner, category, "Treats", 200m);
        await Shop.ReceiveAsync(test, owner, supplier,
            new ReceiptLineInput(food, 10, 500m, 800m, "F", Shop.Today.AddDays(90)),
            new ReceiptLineInput(treats, 10, 100m, 200m, "T", Shop.Today.AddDays(90)));
        await Shop.SellAsync(test, cashier, new BillCart(Guid.NewGuid(),
            [Shop.Line(food, 2, 800m), Shop.Line(treats, 1, 200m)], null));

        var reports = test.Get<ReportService>();
        var summary = await reports.SummaryAsync(Shop.Today, Shop.Today, food);
        var hours = await reports.SalesByPeriodAsync(Shop.Today, Shop.Today, SalesGrouping.Hour, food);
        Assert.Equal(1800m, (await reports.SummaryAsync(Shop.Today, Shop.Today)).Sales);
        Assert.Equal(1600m, summary.Sales);
        Assert.Equal(600m, summary.Profit);
        Assert.Equal(2, summary.Units);
        Assert.Equal(summary.Sales, hours.Sum(row => row.Sales));
        Assert.Equal(summary.Units, hours.Sum(row => row.Units));
    }

    [Fact]
    public async Task Backup_restore_brings_back_the_data_and_keeps_a_safety_copy()
    {
        var (test, owner, cashier, sup, cat) = await Shop.OpenAsync();
        await using var _ = test;
        var p = await Shop.ProductAsync(test, owner, cat, "Kitten 2 kg", 5000m);
        await Shop.ReceiveAsync(test, owner, sup, new ReceiptLineInput(p, 10, 4000m, 5000m, "K", Shop.Today.AddDays(200)));
        var backups = test.Get<BackupService>();

        var copy = await backups.CreateAsync(BackupKind.Manual, owner);
        Assert.True(File.Exists(copy.FullPath));
        await Shop.SellAsync(test, cashier, new BillCart(Guid.NewGuid(), [Shop.Line(p, 4, 5000m)], null));
        Assert.Equal(6, (await Shop.StockAsync(test, p)).Stock);

        await Assert.ThrowsAsync<PosException>(() => backups.RestoreAsync(copy.FullPath, cashier));
        await backups.RestoreAsync(copy.FullPath, owner);

        Assert.Equal(10, (await Shop.StockAsync(test, p)).Stock);
        Assert.Contains(backups.List(), b => b.Kind == BackupKind.PreRestore);
    }

    [Fact]
    public async Task Daily_backup_is_made_once_a_day()
    {
        var (test, _, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        var backups = test.Get<BackupService>();
        Assert.NotNull(await backups.EnsureDailyAsync());
        Assert.Null(await backups.EnsureDailyAsync());
        Assert.Single(backups.List(), b => b.Kind == BackupKind.Auto);
    }

    [Fact]
    public async Task A_file_that_is_not_a_backup_is_refused()
    {
        var (test, owner, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        var bad = Path.Combine(test.Paths.Root, "bad.db");
        await File.WriteAllTextAsync(bad, "not a database at all, just some text to fill the header bytes");
        await Assert.ThrowsAsync<PosException>(() => test.Get<BackupService>().RestoreAsync(bad, owner));
    }

    [Fact]
    public async Task Bill_with_missing_user_row_still_appears_in_list_get_and_reports()
    {
        var (test, owner, _, _, cat) = await Shop.OpenAsync();
        await using var _ = test;
        var p = await Shop.ProductAsync(test, owner, cat, "Orphan Test Food", 1500m);
        var now = test.Clock.Now.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

        // Insert a sale pointing to a missing CashierId (99999) with FK checks off, simulating an orphaned user row.
        int saleId;
        await using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(DataServiceCollectionExtensions.ConnectionStringFor(test.Paths.DatabaseFile)))
        {
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                PRAGMA foreign_keys = OFF;
                INSERT INTO Sales (ClientId, Number, Status, CashierId, Subtotal, LineDiscountTotal, BillDiscountValue, BillDiscountAmount, Total, Paid, Change, CostTotal, CreatedAt, UpdatedAt)
                VALUES ($cid, 9901, 0, 99999, 150000, 0, 0, 0, 150000, 150000, 0, 100000, $now, $now);
                SELECT last_insert_rowid();
                """;
            cmd.Parameters.AddWithValue("$cid", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("$now", now);
            saleId = Convert.ToInt32(await cmd.ExecuteScalarAsync(), System.Globalization.CultureInfo.InvariantCulture);

            await using var lineCmd = conn.CreateCommand();
            lineCmd.CommandText = """
                INSERT INTO SaleLines (SaleId, LineNo, ProductId, ProductName, Barcode, Qty, ListPrice, UnitPrice, DiscountValue, DiscountAmount, BillDiscountShare, LineTotal, CostTotal, CreatedAt, UpdatedAt)
                VALUES ($sid, 1, $pid, 'Orphan Test Food', '2000001', 1, 150000, 150000, 0, 0, 0, 150000, 100000, $now, $now);
                INSERT INTO Payments (SaleId, Method, Amount, Tendered, CreatedAt, UpdatedAt)
                VALUES ($sid, 0, 150000, 150000, $now, $now);
                """;
            lineCmd.Parameters.AddWithValue("$sid", saleId);
            lineCmd.Parameters.AddWithValue("$pid", p);
            lineCmd.Parameters.AddWithValue("$now", now);
            await lineCmd.ExecuteNonQueryAsync();
        }

        var sales = test.Get<SaleService>();
        var view = await sales.GetAsync(saleId);
        Assert.NotNull(view);
        Assert.Single(view.Lines);
        var list = await sales.ListAsync(Shop.Today, Shop.Today);
        Assert.Contains(list, b => b.Id == saleId);
        var summary = await test.Get<ReportService>().SummaryAsync(Shop.Today, Shop.Today);
        Assert.Equal(1, summary.Bills);
        Assert.Equal(1500m, summary.Sales);
    }

    [Fact]
    public async Task Large_dataset_search_and_past_bills_meet_speed_targets()
    {
        var (test, owner, _, _, cat) = await Shop.OpenAsync();
        await using var _ = test;
        var now = test.Clock.Now.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        await using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(DataServiceCollectionExtensions.ConnectionStringFor(test.Paths.DatabaseFile)))
        {
            await conn.OpenAsync();
            await using var tx = conn.BeginTransaction();
            await using (var pCmd = conn.CreateCommand())
            {
                pCmd.Transaction = tx;
                pCmd.CommandText = """
                    INSERT INTO Products (Name, Barcode, CategoryId, Unit, CostPrice, SellingPrice, ReorderLevel, TracksExpiry, PriceChoice, IsMedicine, StockQty, IsActive, CreatedAt, UpdatedAt)
                    VALUES ($name, $bc, $cat, 0, 10000, 15000, 5, 0, 0, 0, 10, 1, $now, $now);
                    """;
                var n = pCmd.Parameters.Add("$name", Microsoft.Data.Sqlite.SqliteType.Text);
                var b = pCmd.Parameters.Add("$bc", Microsoft.Data.Sqlite.SqliteType.Text);
                pCmd.Parameters.AddWithValue("$cat", cat);
                pCmd.Parameters.AddWithValue("$now", now);
                for (var i = 1; i <= 10_000; i++)
                {
                    n.Value = $"Vet Product {i:D5}";
                    b.Value = $"299{i:D10}";
                    pCmd.ExecuteNonQuery();
                }
            }
            await using (var sCmd = conn.CreateCommand())
            {
                sCmd.Transaction = tx;
                sCmd.CommandText = """
                    INSERT INTO Sales (ClientId, Number, Status, CashierId, Subtotal, LineDiscountTotal, BillDiscountValue, BillDiscountAmount, Total, Paid, Change, CostTotal, CreatedAt, UpdatedAt)
                    VALUES ($cid, $num, 0, $cashier, 15000, 0, 0, 0, 15000, 15000, 0, 10000, $now, $now);
                    """;
                var cid = sCmd.Parameters.Add("$cid", Microsoft.Data.Sqlite.SqliteType.Text);
                var num = sCmd.Parameters.Add("$num", Microsoft.Data.Sqlite.SqliteType.Integer);
                sCmd.Parameters.AddWithValue("$cashier", owner.Id);
                sCmd.Parameters.AddWithValue("$now", now);
                for (var i = 1; i <= 50_000; i++)
                {
                    cid.Value = Guid.NewGuid().ToString();
                    num.Value = 2000 + i;
                    sCmd.ExecuteNonQuery();
                }
            }
            tx.Commit();
        }

        var catalog = test.Get<CatalogService>();
        var sales = test.Get<SaleService>();
        // Warm up EF query plan
        await catalog.SearchAsync("Vet Product 09999", limit: 30);
        await sales.ListAsync(Shop.Today.AddDays(-1), Shop.Today.AddDays(1), take: 50);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var found = await catalog.SearchAsync("Vet Product 0999", limit: 30);
        var searchMs = sw.ElapsedMilliseconds;
        Assert.NotEmpty(found);
        Assert.True(searchMs < 100, $"Search took {searchMs} ms (target < 100 ms)");

        sw.Restart();
        var page = await sales.ListAsync(Shop.Today.AddDays(-1), Shop.Today.AddDays(1), take: 50);
        var billsMs = sw.ElapsedMilliseconds;
        Assert.Equal(50, page.Count);
        Assert.True(billsMs < 300, $"Past bills page took {billsMs} ms (target < 300 ms)");
    }

    [Fact]
    public async Task Appearance_lite_mode_setting_defaults_to_auto_and_persists_overrides()
    {
        var (test, owner, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        var settings = test.Get<SettingsService>();

        var initial = await settings.GetAsync<VetPos.Core.Settings.AppearanceSettings>(VetPos.Core.Settings.AppearanceSettings.Key);
        Assert.Null(initial.LiteMode);

        await settings.SaveAsync(VetPos.Core.Settings.AppearanceSettings.Key, initial with { LiteMode = true }, owner);
        var savedOn = await settings.GetAsync<VetPos.Core.Settings.AppearanceSettings>(VetPos.Core.Settings.AppearanceSettings.Key);
        Assert.True(savedOn.LiteMode);

        await settings.SaveAsync(VetPos.Core.Settings.AppearanceSettings.Key, savedOn with { LiteMode = false }, owner);
        var savedOff = await settings.GetAsync<VetPos.Core.Settings.AppearanceSettings>(VetPos.Core.Settings.AppearanceSettings.Key);
        Assert.False(savedOff.LiteMode);
    }
}
