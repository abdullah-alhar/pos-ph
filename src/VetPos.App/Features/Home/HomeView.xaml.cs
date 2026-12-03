using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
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

    private readonly ObservableCollection<HomeTile> _cards = [];

    private static readonly HomeTile[] Tiles =
    [
        new("Billing", "\uE8A5", "Teal"),
        new("Stock in", "\uE7B8", "Blue"),
        new("Products", "\uE719", "Amber"),
        new("Reports", "\uE9D2", "Purple"),
        new("Labels", "\uE8EC", "Grey"),
        new("Held bills", "\uE769", "Amber", "billing:held"),
        new("Past bills", "\uE81C", "Grey", "billing:past"),
        new("Customers", "\uE716", "Teal", "billing:customer"),
        new("Bill editor", "\uE70F", "Red"),
        new("Settings", "\uE713", "Grey"),
        new("AI Assistant", "", "Purple"),
        new("Lock", "\uE72E", "Blue", "home:lock"),
    ];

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
        foreach (var tile in Tiles)
            if (tile.Target is not null || Items.Any(item => item.Title == tile.Title))
                _cards.Add(tile);
    }

    public static readonly DependencyProperty ColumnCountProperty =
        DependencyProperty.Register(nameof(ColumnCount), typeof(int),
            typeof(HomeView), new PropertyMetadata(6));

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
            ColumnCount = e.NewSize.Width >= 760 ? 6 : 4;
    }

    private void QuickAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: HomeTile tile } || DataContext is not HomeViewModel vm) return;
        if (tile.Target is not null)
        {
            vm.OpenTargetCommand.Execute(tile.Target);
            return;
        }
        var item = Items?.FirstOrDefault(n => n.Title == tile.Title);
        if (item is not null) vm.OpenCommand.Execute(item);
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

public sealed record HomeTile(string Title, string Icon, string Tone, string? Target = null)
{
    public bool IsAi => Title == "AI Assistant";
}
