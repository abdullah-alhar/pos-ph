using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VetPos.App.DesignSystem;
using VetPos.App.DesignSystem.Controls;
using VetPos.App.Infrastructure;
using VetPos.Core.Domain;
using VetPos.Core.Pricing;
using VetPos.Data.Services;

namespace VetPos.App.Features.Billing;

public enum PastBillAction { Print, Change, Return }

public sealed record PastBillChoice(PastBillAction Action, int SaleId, int Number);

/// <summary>
/// Past bills (F7): search by bill number, customer, item or date; 64 px list on the left,
/// printable invoice preview on the right with Reprint, Edit bill, and Return items actions.
/// </summary>
public static class PastBillsDialog
{
    public static async Task<PastBillChoice?> ShowAsync(
        IDialogService dialogs,
        SaleService sales,
        ShopClock clock,
        int? initialSaleId = null,
        bool editMode = false,
        bool canEdit = true)
    {
        var subtitle = editMode
            ? "Edit mode — review the bill below and choose Edit bill or Return items."
            : "Search by bill number, customer or item. Reprint, edit, or return items.";
        var sheet = new DialogSheet(dialogs, "Past bills", subtitle, 1120);
        var days = 0;
        SaleView? current = null;

        // ───── Top: search + date filter ─────
        var search = DialogSheet.Input(null, placeholder: "Bill #, customer or item (e.g. 1024)");
        search.MinHeight = 52;
        Ds.SetIcon(search, "\uE721");
        var range = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12, 0, 0, 0) };
        var rangeButtons = new List<RadioButton>();
        foreach (var (label, d) in new[] { ("Today", 0), ("Yesterday", 1), ("Last 7 days", 7), ("Last 30 days", 30) })
        {
            var rb = new RadioButton { Content = label, GroupName = "pastrange", Focusable = false, Tag = d, IsChecked = d == 0, FontSize = 14 };
            rb.SetResourceReference(FrameworkElement.StyleProperty, "Segment");
            range.Children.Add(rb);
            rangeButtons.Add(rb);
        }
        var rangeBox = new Border { CornerRadius = new CornerRadius(10), Padding = new Thickness(3), Child = range };
        rangeBox.SetResourceReference(Border.BackgroundProperty, "Brush.SurfaceSunken");
        var top = new DockPanel { Margin = new Thickness(0, 4, 0, 14) };
        DockPanel.SetDock(rangeBox, Dock.Right);
        top.Children.Add(rangeBox);
        top.Children.Add(search);
        sheet.Add(top);

        // ───── Edit-mode notice ─────
        if (editMode)
        {
            var banner = new Border { CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 12) };
            banner.SetResourceReference(Border.BackgroundProperty, "Brush.AccentSoft");
            var bannerText = new TextBlock
            {
                Text = "Edit mode active — pick Edit bill or Return items below to load this bill into Billing (original bill is logged).",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
            };
            bannerText.SetResourceReference(TextBlock.ForegroundProperty, "Brush.AccentText");
            banner.Child = bannerText;
            sheet.Add(banner);
        }

        // ───── Left: 64 px bill list · Right: full preview ─────
        var list = new ListBox { Height = 440, Focusable = true };
        list.SetResourceReference(FrameworkElement.StyleProperty, "Table");
        list.ItemTemplate = BillTemplate();
        var listCard = new Border { CornerRadius = new CornerRadius(14), Child = list, Margin = new Thickness(0, 0, 16, 0), ClipToBounds = true };
        listCard.SetResourceReference(Border.BackgroundProperty, "Brush.Surface");
        listCard.SetResourceReference(Border.EffectProperty, "Shadow.Card");

        var detail = new StackPanel();
        var detailScroll = new ScrollViewer { Content = detail, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Height = 440, Focusable = false };
        var detailCard = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(22, 18, 22, 18), Child = detailScroll };
        detailCard.SetResourceReference(Border.BackgroundProperty, "Brush.SurfaceSubtle");

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(410) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(detailCard, 1);
        grid.Children.Add(listCard);
        grid.Children.Add(detailCard);
        sheet.Add(grid);

        sheet.Button("Close", () => sheet.Close(null), key: "Esc");
        var returnButton = sheet.Button("Return items", () => { if (current is { } c && c.Status != SaleStatus.Voided) sheet.Close(new PastBillChoice(PastBillAction.Return, c.Id, c.Number)); }, key: "F4");
        var editButton = sheet.Button("Edit bill", () => { if (current is { } c && c.Status != SaleStatus.Voided) sheet.Close(new PastBillChoice(PastBillAction.Change, c.Id, c.Number)); },
            style: editMode ? "Button.Primary" : "Button.Outline", key: "F2");
        var printButton = sheet.Button("Reprint", () => { if (current is { } c) sheet.Close(new PastBillChoice(PastBillAction.Print, c.Id, c.Number)); },
            style: editMode ? "Button.Outline" : "Button.Primary", key: "Enter");
        if (!canEdit)
        {
            returnButton.ToolTip = "Requires owner approval PIN";
            editButton.ToolTip = "Requires owner approval PIN";
        }
        returnButton.IsEnabled = editButton.IsEnabled = printButton.IsEnabled = false;

        static TextBlock T(string text, double size = 14, string? brush = null, FontWeight? weight = null, HorizontalAlignment align = HorizontalAlignment.Left)
        {
            var t = new TextBlock { Text = text, FontSize = size, FontWeight = weight ?? FontWeights.Normal, HorizontalAlignment = align, TextWrapping = TextWrapping.Wrap };
            if (brush is not null) t.SetResourceReference(TextBlock.ForegroundProperty, brush);
            System.Windows.Documents.Typography.SetNumeralAlignment(t, FontNumeralAlignment.Tabular);
            return t;
        }

        void ShowDetail(SaleView? s)
        {
            current = s;
            detail.Children.Clear();
            if (s is null)
            {
                detail.Children.Add(T("Choose a bill on the left to inspect its items, print a copy, edit, or return items.", 15, "Brush.TextSecondary"));
                return;
            }
            var head = new DockPanel();
            var status = new Border { VerticalAlignment = VerticalAlignment.Center, Child = new TextBlock { Text = s.Status == SaleStatus.Voided ? "Voided" : "Paid" } };
            status.SetResourceReference(FrameworkElement.StyleProperty, s.Status == SaleStatus.Voided ? "Badge.Danger" : "Badge.Success");
            DockPanel.SetDock(status, Dock.Right);
            head.Children.Add(status);
            head.Children.Add(T($"Bill #{s.Number}", 24, null, FontWeights.Bold));
            detail.Children.Add(head);
            detail.Children.Add(T($"{s.CreatedAtLocal.ToString("dddd dd/MM/yyyy, h:mm tt", CultureInfo.InvariantCulture)} · Cashier: {s.Cashier}", 14, "Brush.TextSecondary"));
            if (s.Status == SaleStatus.Voided)
            {
                var v = T($"Voided {s.VoidedAtLocal?.ToString("dd/MM/yyyy, h:mm tt", CultureInfo.InvariantCulture)} by {s.VoidedBy}: {s.VoidReason}", 14, "Brush.Danger", FontWeights.Medium);
                v.Margin = new Thickness(0, 6, 0, 0);
                detail.Children.Add(v);
            }
            if (!string.IsNullOrWhiteSpace(s.Note))
            {
                var n = T(s.Note, 14, "Brush.TextSecondary");
                n.Margin = new Thickness(0, 4, 0, 0);
                detail.Children.Add(n);
            }

            var lines = new Grid { Margin = new Thickness(0, 16, 0, 0) };
            lines.ColumnDefinitions.Add(new ColumnDefinition());
            lines.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var r = 0;
            foreach (var l in s.Lines)
            {
                lines.RowDefinitions.Add(new RowDefinition());
                var name = new StackPanel { Margin = new Thickness(0, 0, 12, 10) };
                name.Children.Add(T(l.Name, 16, null, FontWeights.SemiBold));
                var sub = $"{l.Qty} × {Money.Format(l.UnitPrice, true)}";
                if (l.PriceChanged) sub += $"  (shelf {Money.Format(l.ListPrice, true)})";
                if (l.DiscountAmount > 0) sub += $"  ·  discount − {Money.Format(l.DiscountAmount, true)}";
                name.Children.Add(T(sub, 14, "Brush.TextSecondary"));
                var total = T(Money.Format(l.LineTotal, true), 16, null, FontWeights.SemiBold, HorizontalAlignment.Right);
                Grid.SetRow(name, r); Grid.SetRow(total, r); Grid.SetColumn(total, 1);
                lines.Children.Add(name); lines.Children.Add(total);
                r++;
            }
            detail.Children.Add(lines);
            var rule = new Border { Height = 1, Margin = new Thickness(0, 4, 0, 12) };
            rule.SetResourceReference(Border.BackgroundProperty, "Brush.Line");
            detail.Children.Add(rule);

            void Sum(string label, string value, bool strong = false)
            {
                var g = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                g.Children.Add(T(label, strong ? 18 : 14, strong ? null : "Brush.TextSecondary", strong ? FontWeights.SemiBold : FontWeights.Normal));
                g.Children.Add(T(value, strong ? 24 : 14, null, strong ? FontWeights.Bold : FontWeights.Normal, HorizontalAlignment.Right));
                detail.Children.Add(g);
            }
            Sum("Subtotal", Money.Format(s.Subtotal, true));
            if (s.LineDiscountTotal > 0) Sum("Item discounts", "− " + Money.Format(s.LineDiscountTotal, true));
            if (s.BillDiscountAmount > 0) Sum("Bill discount", "− " + Money.Format(s.BillDiscountAmount, true));
            Sum("Total", Money.Format(s.Total, true), strong: true);
            foreach (var p in s.Payments)
                Sum($"Paid by {SaleService.MethodName(p.Method).ToLowerInvariant()}{(string.IsNullOrWhiteSpace(p.Reference) ? "" : $" ({p.Reference})")}",
                    Money.Format(p.Method == PaymentMethod.Cash && p.Tendered > 0 ? p.Tendered : p.Amount, true));
            if (s.Change > 0) Sum("Change given", Money.Format(s.Change, true));
            printButton.IsEnabled = true;
            returnButton.IsEnabled = editButton.IsEnabled = s.Status != SaleStatus.Voided;
        }

        async Task LoadAsync(int? selectId = null)
        {
            var text = search.Text.Trim().TrimStart('#');
            var to = clock.Today.AddDays(days == 1 ? -1 : 0);
            var from = days switch { 0 => clock.Today, 1 => clock.Today.AddDays(-1), _ => clock.Today.AddDays(-days + 1) };
            var rows = await sales.ListAsync(from, to, text.Length > 0 ? text : null);
            list.ItemsSource = rows;
            if (selectId is { } wanted)
            {
                var idx = -1;
                for (var i = 0; i < rows.Count; i++)
                    if (rows[i].Id == wanted) { idx = i; break; }
                if (idx >= 0)
                {
                    list.SelectedIndex = idx;
                    list.ScrollIntoView(rows[idx]);
                }
                else
                {
                    ShowDetail(await sales.GetAsync(wanted));
                    return;
                }
            }
            else
            {
                list.SelectedIndex = rows.Count > 0 ? 0 : -1;
            }

            if (rows.Count == 0)
            {
                ShowDetail(null);
                detail.Children.Clear();
                detail.Children.Add(T(text.Length > 0 ? $"No bills match \"{text}\"." : "No bills for these days.", 15, "Brush.TextSecondary"));
                printButton.IsEnabled = editButton.IsEnabled = returnButton.IsEnabled = false;
            }
        }

        async Task SafeLoad(int? selectId = null)
        {
            try { await LoadAsync(selectId); }
            catch (Exception ex) { ErrorHandling.Show(ex); }
        }

        list.SelectionChanged += async (_, _) => { try { ShowDetail(list.SelectedItem is BillRow b ? await sales.GetAsync(b.Id) : null); } catch (Exception ex) { ErrorHandling.Show(ex); } };
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        timer.Tick += async (_, _) => { timer.Stop(); await SafeLoad(); };
        search.TextChanged += (_, _) => { timer.Stop(); timer.Start(); };
        foreach (var rb in rangeButtons)
            rb.Checked += async (_, _) => { days = (int)rb.Tag; await SafeLoad(); };
        search.PreviewKeyDown += (_, e) =>
        {
            if (e.Key is Key.Down or Key.Up && list.Items.Count > 0)
            {
                list.SelectedIndex = Math.Clamp(list.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, list.Items.Count - 1);
                list.ScrollIntoView(list.SelectedItem);
                e.Handled = true;
            }
        };

        sheet.OnEnter = () =>
        {
            if (current is not { } c) return;
            sheet.Close(editMode && c.Status != SaleStatus.Voided
                ? new PastBillChoice(PastBillAction.Change, c.Id, c.Number)
                : new PastBillChoice(PastBillAction.Print, c.Id, c.Number));
        };
        sheet.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.F2 && current is { Status: not SaleStatus.Voided } c)
            {
                sheet.Close(new PastBillChoice(PastBillAction.Change, c.Id, c.Number));
                e.Handled = true;
            }
            else if (e.Key == Key.F4 && current is { Status: not SaleStatus.Voided } c2)
            {
                sheet.Close(new PastBillChoice(PastBillAction.Return, c2.Id, c2.Number));
                e.Handled = true;
            }
        };
        search.Loaded += async (_, _) => { search.Focus(); await SafeLoad(initialSaleId); };
        return await dialogs.ShowAsync(sheet) as PastBillChoice;
    }

    private static DataTemplate BillTemplate()
    {
        const string xaml = """
            <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
              <Grid MinHeight="64" Margin="0,2">
                <Grid.ColumnDefinitions>
                  <ColumnDefinition />
                  <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>
                <StackPanel VerticalAlignment="Center">
                  <TextBlock FontSize="17" FontWeight="SemiBold"><Run Text="Bill #" /><Run Text="{Binding Number, Mode=OneWay}" /></TextBlock>
                  <TextBlock FontSize="14" Foreground="{DynamicResource Brush.TextSecondary}"><Run Text="{Binding CreatedAtLocal, Mode=OneWay, StringFormat='dd/MM, h:mm tt'}" /><Run Text=" · " /><Run Text="{Binding Cashier, Mode=OneWay}" /><Run Text=" · " /><Run Text="{Binding Methods, Mode=OneWay}" /></TextBlock>
                </StackPanel>
                <StackPanel Grid.Column="1" HorizontalAlignment="Right" VerticalAlignment="Center">
                  <TextBlock Text="{Binding Total, StringFormat='Rs {0:N2}'}" FontSize="17" FontWeight="Bold" HorizontalAlignment="Right" />
                  <Border x:Name="State" Style="{DynamicResource Badge.Danger}" HorizontalAlignment="Right" Margin="0,4,0,0" Visibility="Collapsed">
                    <TextBlock Text="Voided" />
                  </Border>
                </StackPanel>
              </Grid>
              <DataTemplate.Triggers>
                <DataTrigger Binding="{Binding Status}" Value="Voided">
                  <Setter TargetName="State" Property="Visibility" Value="Visible" />
                </DataTrigger>
              </DataTemplate.Triggers>
            </DataTemplate>
            """;
        return (DataTemplate)System.Windows.Markup.XamlReader.Parse(xaml);
    }
}
