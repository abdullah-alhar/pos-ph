using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using VetPos.App.Shell;

namespace VetPos.App.Features.Home;

public partial class HomeView : UserControl
{
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(nameof(Items), typeof(ObservableCollection<NavItem>),
            typeof(HomeView), new PropertyMetadata(null, OnItemsChanged));

    public ObservableCollection<NavItem>? Items
    {
        get => (ObservableCollection<NavItem>?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    private readonly ObservableCollection<NavItem> _cards = [];

    private static bool IsCardItem(NavItem n) =>
        !string.Equals(n.Title, "Home", StringComparison.OrdinalIgnoreCase);

    private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var view = (HomeView)d;
        if (e.OldValue is ObservableCollection<NavItem> old) old.CollectionChanged -= view.OnNavItemsChanged;
        if (e.NewValue is ObservableCollection<NavItem> now) now.CollectionChanged += view.OnNavItemsChanged;
        view.RebuildCards();
    }

    private void OnNavItemsChanged(object? sender, NotifyCollectionChangedEventArgs e) => RebuildCards();

    private void RebuildCards()
    {
        _cards.Clear();
        if (Items is null) return;
        // 4 focused quick tiles only (the sidebar already lists every screen).
        string[] wanted = ["Stock in", "Products", "Reports", "Bill editor", "Labels"];
        foreach (var title in wanted)
        {
            var item = Items.FirstOrDefault(n => string.Equals(n.Title, title, StringComparison.OrdinalIgnoreCase));
            if (item is not null && _cards.Count < 4) _cards.Add(item);
        }
    }

    public static readonly DependencyProperty ColumnCountProperty =
        DependencyProperty.Register(nameof(ColumnCount), typeof(int),
            typeof(HomeView), new PropertyMetadata(4));

    public int ColumnCount
    {
        get => (int)GetValue(ColumnCountProperty);
        set => SetValue(ColumnCountProperty, value);
    }

    public HomeView()
    {
        InitializeComponent();
        CardList.ItemsSource = _cards;
        SizeChanged += (_, e) =>
            ColumnCount = e.NewSize.Width >= 760 ? 4 : 2;
    }

    private void QuickAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string title }) return;
        var item = Items?.FirstOrDefault(n =>
            string.Equals(n.Title, title, StringComparison.OrdinalIgnoreCase));
        if (item is not null && DataContext is HomeViewModel vm && vm.OpenCommand.CanExecute(item))
            vm.OpenCommand.Execute(item);
    }

    private Button? CardAt(int index) =>
        CardList.ItemContainerGenerator.ContainerFromIndex(index) is ContentPresenter cp
        && VisualTreeHelper.GetChildrenCount(cp) > 0
            ? VisualTreeHelper.GetChild(cp, 0) as Button
            : null;

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key is not (Key.Left or Key.Right or Key.Up or Key.Down)) return;

        int count = _cards.Count;
        if (count == 0) return;

        int idx = -1;
        for (int i = 0; i < count; i++)
            if (ReferenceEquals(CardAt(i), Keyboard.FocusedElement)) { idx = i; break; }
        if (idx < 0) return;

        int cols = Math.Max(1, ColumnCount);
        int next = e.Key switch
        {
            Key.Right => (idx + 1) % count,
            Key.Left  => (idx - 1 + count) % count,
            Key.Down  => Math.Min(idx + cols, count - 1),
            Key.Up    => Math.Max(idx - cols, 0),
            _         => idx,
        };

        if (next != idx && CardAt(next) is { } target)
        {
            target.Focus();
            e.Handled = true;
        }
    }
}

public sealed class HomeTitleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string title && string.Equals(title, "Billing", StringComparison.OrdinalIgnoreCase) ? "New sale" : value ?? string.Empty;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Gives each section card a short plain-language help line.</summary>
public sealed class NavDescriptionConverter : IValueConverter
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Billing"]      = "Make a sale and print the bill",
        ["Stock in"]     = "Add new stock when goods arrive",
        ["Products"]     = "Food, medicine, extras and prices",
        ["Labels"]       = "Print price and shelf labels",
        ["Reports"]      = "Sales, profit and stock reports",
        ["Bill editor"]  = "Design receipt layout and logo",
        ["Receipt"]      = "Design receipt layout and logo",
        ["Settings"]     = "Shop details, printer and backups",
        ["AI Assistant"] = "Ask questions about your shop",
    };

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string title && Map.TryGetValue(title, out var text) ? text : string.Empty;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
