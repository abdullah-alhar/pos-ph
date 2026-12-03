using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace VetPos.App.Features.Start;

/// <summary>
/// The sign-in / unlock PIN control: dots that fill as you type, a phone-style keypad
/// (⌫ · 0 · →), Enter or → submits. Shows a hint or an error under the dots.
/// </summary>
public partial class PinEntry : UserControl
{
    public static readonly DependencyProperty HintProperty =
        DependencyProperty.Register(nameof(Hint), typeof(string), typeof(PinEntry), new PropertyMetadata("Type your PIN", (d, _) => ((PinEntry)d).ShowMessage()));
    public static readonly DependencyProperty ErrorProperty =
        DependencyProperty.Register(nameof(Error), typeof(string), typeof(PinEntry), new PropertyMetadata(null, (d, e) => ((PinEntry)d).OnError(e.NewValue as string)));

    public event EventHandler? Submitted;

    private bool _clearing;

    public PinEntry()
    {
        InitializeComponent();
        Box.PasswordChanged += (_, _) =>
        {
            DrawDots();
            if (!_clearing && Error is not null) SetCurrentValue(ErrorProperty, null);
        };
        Box.GotKeyboardFocus += (_, _) => UpdateFocusRing();
        Box.LostKeyboardFocus += (_, _) => UpdateFocusRing();
        Box.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                Submit();
            }
            else if (e.Key == Key.Escape && Box.Password.Length > 0)
            {
                e.Handled = true;
                Clear();
            }
        };
        // Only digits.
        Box.PreviewTextInput += (_, e) => e.Handled = !e.Text.All(char.IsAsciiDigit);
        DataObject.AddPastingHandler(Box, (_, e) => e.CancelCommand());
        DotsBox.MouseLeftButtonDown += (_, _) => FocusInput();
        Loaded += (_, _) =>
        {
            if (Keys.Children.Count == 0) BuildKeys();
            DrawDots();
            ShowMessage();
            UpdateFocusRing();
        };
    }

    public bool UseSignInDesign { get; set; }

    private void BuildKeys()
    {
        if (UseSignInDesign)
        {
            DotsBox.Height = 24;
            DotsBox.Padding = new Thickness(4, 0, 4, 0);
            DotsBox.MinWidth = 0;
            DotsBox.Background = Brushes.Transparent;
            DotsBox.BorderThickness = new Thickness(0);
            Dots.Height = 16;
            FocusRing.Margin = new Thickness(-3);
            FocusRing.BorderThickness = new Thickness(1);
            MessageBox.Margin = new Thickness(0, 10, 0, 0);
            MessageBox.Padding = new Thickness(0);
            MessageBox.MinHeight = 18;
            Message.FontSize = 13;
            SignInHint.Visibility = Visibility.Visible;
            SignInHint.SetResourceReference(TextBlock.ForegroundProperty, "SignIn.Muted");
            SignInButton.Visibility = Visibility.Visible;
            SignInButton.SetResourceReference(BackgroundProperty, "SignIn.Accent");
            Keys.Margin = new Thickness(0, 7, 0, 0);
        }
        foreach (var key in new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", UseSignInDesign ? "clear" : "back", "0", UseSignInDesign ? "back" : "go" })
        {
            var b = new Button { Tag = key };
            b.SetResourceReference(StyleProperty, key switch { "go" => "PinKey.Go", "back" or "clear" => "PinKey.Plain", _ => "PinKey" });
            b.Content = key switch
            {
                "clear" => "Clear",
                "back" => UseSignInDesign ? BackspaceIcon() : Glyph("", 22),
                "go" => Glyph("", 22),
                _ => key,
            };
            if (UseSignInDesign)
            {
                b.Width = b.Height = 72;
                b.Margin = new Thickness(7);
                b.FontSize = key == "clear" ? 14 : 26;
                b.FontWeight = FontWeights.SemiBold;
                b.SetResourceReference(FontFamilyProperty, "SignIn.Font");
                var plain = key is "clear" or "back";
                b.Background = plain ? Brushes.Transparent : Brushes.White;
                b.SetResourceReference(ForegroundProperty, plain ? "SignIn.Muted" : "SignIn.Ink");
                if (!plain) b.SetResourceReference(BorderBrushProperty, "SignIn.Line");
            }
            b.ToolTip = key switch { "back" => "Delete (Backspace)", "go" => "Sign in (Enter)", _ => null };
            System.Windows.Automation.AutomationProperties.SetName(b, key switch { "back" => "Backspace", "clear" => "Clear", "go" => "Sign in", _ => key });
            b.Click += OnKey;
            Keys.Children.Add(b);
        }
    }

    public string Hint { get => (string)GetValue(HintProperty); set => SetValue(HintProperty, value); }
    public string? Error { get => (string?)GetValue(ErrorProperty); set => SetValue(ErrorProperty, value); }

    public string Password => Box.Password;

    public void Clear()
    {
        _clearing = true;
        try { Box.Clear(); }
        finally { _clearing = false; }
    }

    public void FocusInput() => Dispatcher.BeginInvoke(() => Box.Focus(), System.Windows.Threading.DispatcherPriority.Input);

    private void UpdateFocusRing()
    {
        FocusRing.Visibility = Box.IsKeyboardFocused ? Visibility.Visible : Visibility.Collapsed;
        FocusRing.SetResourceReference(Border.BorderBrushProperty, Error is null ? "Brush.Accent" : "Brush.Danger");
    }

    private void Submit()
    {
        if (Box.Password.Length == 0) { SetCurrentValue(ErrorProperty, "Type your PIN first."); return; }
        Submitted?.Invoke(this, EventArgs.Empty);
    }

    private void OnSignInClick(object sender, RoutedEventArgs e)
    {
        Submit();
        FocusInput();
    }

    private void OnKey(object sender, RoutedEventArgs e)
    {
        var key = (string)((Button)sender).Tag;
        var pin = Box.Password;
        switch (key)
        {
            case "go": Submit(); break;
            case "clear": Box.Clear(); break;
            case "back": Box.Password = pin.Length > 0 ? pin[..^1] : ""; break;
            default: if (pin.Length < Box.MaxLength) Box.Password = pin + key; break;
        }
        Box.Focus();
    }

    private void OnError(string? error)
    {
        ShowMessage();
        UpdateFocusRing();
        if (error is null) return;
        Clear();
        DrawDots();
        Box.Focus();
        DesignSystem.Motion.Shake(DotsBox);
    }

    private void ShowMessage()
    {
        var hasError = !string.IsNullOrEmpty(Error);
        if (UseSignInDesign)
        {
            SignInHint.Text = Hint;
            Message.Text = Error ?? "";
            Message.SetResourceReference(TextBlock.ForegroundProperty, "SignIn.Error");
            Message.FontWeight = FontWeights.SemiBold;
            return;
        }
        Message.Text = hasError ? Error! : Hint;
        Message.SetResourceReference(TextBlock.ForegroundProperty, hasError ? "Brush.Danger" : "Brush.TextSecondary");
        Message.FontWeight = hasError ? FontWeights.SemiBold : FontWeights.Normal;
        if (hasError)
            MessageBox.SetResourceReference(Border.BackgroundProperty, "Brush.DangerSoft");
        else
            MessageBox.Background = Brushes.Transparent;
        DotsBox.SetResourceReference(Border.BorderBrushProperty, hasError ? "Brush.Danger" : "Brush.Line");
    }

    private void DrawDots()
    {
        var typed = Box.Password.Length;
        var slots = Math.Max(4, typed);
        var hasError = !string.IsNullOrEmpty(Error);
        Dots.Children.Clear();
        for (var i = 0; i < slots; i++)
        {
            var size = UseSignInDesign ? 16 : 20;
            var dot = new Ellipse { Width = size, Height = size, Margin = new Thickness(UseSignInDesign ? 8 : 7, 0, UseSignInDesign ? 8 : 7, 0), StrokeThickness = 2 };
            if (UseSignInDesign)
            {
                dot.SetResourceReference(Shape.StrokeProperty, "SignIn.Accent");
                if (i < typed) dot.SetResourceReference(Shape.FillProperty, "SignIn.Accent");
                else dot.Fill = Brushes.White;
                Dots.Children.Add(dot);
                continue;
            }
            if (i < typed) dot.SetResourceReference(Shape.FillProperty, hasError ? "Brush.Danger" : "Brush.Accent");
            else dot.Fill = Brushes.Transparent;
            dot.SetResourceReference(Shape.StrokeProperty, i < typed ? (hasError ? "Brush.Danger" : "Brush.Accent") : "Brush.LineStrong");
            Dots.Children.Add(dot);
        }
    }

    private static Viewbox BackspaceIcon()
    {
        var outline = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M21,5 L9,5 L3,12 L9,19 L21,19 Z M13,10 L17,14 M17,10 L13,14"),
            StrokeThickness = 1.8,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round
        };
        outline.SetResourceReference(Shape.StrokeProperty, "SignIn.Muted");
        var canvas = new Canvas { Width = 24, Height = 24 };
        canvas.Children.Add(outline);
        return new Viewbox { Width = 26, Height = 26, Child = canvas };
    }

    private static TextBlock Glyph(string glyph, double size)
    {
        var t = new TextBlock { Text = glyph, FontSize = size };
        t.SetResourceReference(TextBlock.FontFamilyProperty, "Font.Icons");
        return t;
    }
}
