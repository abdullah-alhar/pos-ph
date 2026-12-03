using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using VetPos.Printing;

namespace VetPos.App.Features.BillEditor;

public partial class BillEditorView : UserControl
{
    private Point _dragStart;
    private int _dragIndex = -1;

    public BillEditorView()
    {
        InitializeComponent();
        Props.AddHandler(TextBoxBase.TextChangedEvent, new RoutedEventHandler((_, _) => Vm?.Changed()));
        Props.AddHandler(ToggleButton.CheckedEvent, new RoutedEventHandler((_, _) => Vm?.Changed()));
        Props.AddHandler(ToggleButton.UncheckedEvent, new RoutedEventHandler((_, _) => Vm?.Changed()));
        Props.AddHandler(Selector.SelectionChangedEvent, new RoutedEventHandler((_, _) => Vm?.Changed()));
        AiBox.PreviewKeyDown += async (_, e) =>
        {
            if (e.Key != Key.Enter || Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) || Vm is not { } vm) return;
            e.Handled = true;
            await vm.AskAiCommand.ExecuteAsync(null);
        };
        Vm_ChatChanged();
        PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && Vm is { Selected: not null } sel && Keyboard.FocusedElement is not ComboBox)
            {
                sel.ClearSelectionCommand.Execute(null);
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Delete && Keyboard.FocusedElement is not TextBox && Vm is { } vm)
            {
                vm.RemoveCommand.Execute(null);
                e.Handled = true;
            }
        };
    }

    private BillEditorViewModel? Vm => DataContext as BillEditorViewModel;

    private void Vm_ChatChanged()
    {
        DataContextChanged += (_, _) =>
        {
            if (Vm is { } vm)
                vm.AiChat.CollectionChanged += (_, _) => Dispatcher.BeginInvoke(ChatScroll.ScrollToEnd);
        };
    }

    private void OnPaperBackground(object sender, MouseButtonEventArgs e)
    {
        if (!e.Handled) Vm?.ClearSelectionCommand.Execute(null);
    }

    private void OnPreviewClick(object sender, MouseButtonEventArgs e)
    {
        if (Vm is not { } vm || ((FrameworkElement)sender).DataContext is not PreviewLine line) return;
        var piece = vm.Pieces.FirstOrDefault(p => p.Id == line.PieceId);
        e.Handled = true;
        if (piece is not null)
        {
            vm.Selected = piece;
            PieceList.ScrollIntoView(piece);
        }
    }

    private async void OnTemplate(object sender, SelectionChangedEventArgs e)
    {
        if (TemplateBox.SelectedItem is not string name || Vm is not { } vm) return;
        TemplateBox.SelectedItem = null;
        await vm.ApplyTemplateCommand.ExecuteAsync(name);
    }

    // ───────── Drag-to-reorder layers ─────────

    private void OnLayerMouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(PieceList);
        if (e.OriginalSource is DependencyObject d)
        {
            var container = ItemsControl.ContainerFromElement(PieceList, d) as ListBoxItem;
            _dragIndex = container is null ? -1 : PieceList.ItemContainerGenerator.IndexFromContainer(container);
        }
    }

    private void OnLayerMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed || _dragIndex < 0) return;
        var diff = e.GetPosition(PieceList) - _dragStart;
        if (Math.Abs(diff.Y) < SystemParameters.MinimumVerticalDragDistance) return;
        DragDrop.DoDragDrop(PieceList, _dragIndex, DragDropEffects.Move);
        _dragIndex = -1;
    }

    private void OnLayerDrop(object sender, DragEventArgs e)
    {
        if (Vm is null || !e.Data.GetDataPresent(typeof(int))) return;
        var from = (int)e.Data.GetData(typeof(int));
        var pos = e.GetPosition(PieceList);
        var hit = VisualTreeHelper.HitTest(PieceList, pos)?.VisualHit;
        var targetItem = hit is null ? null : ItemsControl.ContainerFromElement(PieceList, hit) as ListBoxItem;
        var to = targetItem is null ? Vm.Pieces.Count - 1 : PieceList.ItemContainerGenerator.IndexFromContainer(targetItem);
        Vm.MovePieceTo(from, to);
    }
}
