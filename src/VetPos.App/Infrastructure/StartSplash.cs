using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using VetPos.App.DesignSystem;
using VetPos.Core.Infrastructure;

namespace VetPos.App.Infrastructure;

/// <summary>
/// Fast startup loading window: appears immediately (&lt; 300 ms) using code-built visuals (no heavy XAML),
/// shows the shop/VetPOS logo with a gentle pulse (skipped in Lite mode), real step text, and a thin bar.
/// </summary>
public sealed class StartSplash
{
    private static readonly Color Surface = Color.FromRgb(0xFF, 0xFF, 0xFF);
    private static readonly Color Ink = Color.FromRgb(0x15, 0x29, 0x2F);
    private static readonly Color Muted = Color.FromRgb(0x4E, 0x62, 0x6B);
    private static readonly Color Teal = Color.FromRgb(0x0F, 0x8B, 0x8D);
    private static readonly Color TealSoft = Color.FromRgb(0xE3, 0xF3, 0xF2);
    private static readonly Color Line = Color.FromRgb(0xD3, 0xDE, 0xDF);
    private static readonly Color Track = Color.FromRgb(0xE9, 0xEE, 0xEE);

    private readonly Window _window;
    private readonly TextBlock _status;
    private readonly Border _logoTile;
    private readonly ScaleTransform? _logoScale;
    private readonly ProgressBar _progress;
    private bool _closed;

    private StartSplash(Window window, TextBlock status, Border logoTile, ScaleTransform? logoScale, ProgressBar progress)
    {
        _window = window;
        _status = status;
        _logoTile = logoTile;
        _logoScale = logoScale;
        _progress = progress;
    }

    public static StartSplash Show()
    {
        var logo = LogoService.Read(Path.Combine(AppPaths.Default().AssetsDir, "logo.png"))
                   ?? new BitmapImage(new Uri("pack://application:,,,/VetPOS;component/Assets/vetpos-256.png"));

        ScaleTransform? logoScale = null;
        var logoTile = new Border
        {
            Width = 76,
            Height = 76,
            CornerRadius = new CornerRadius(16),
            Background = new SolidColorBrush(TealSoft),
            BorderBrush = new SolidColorBrush(Line),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(10),
            HorizontalAlignment = HorizontalAlignment.Center,
            RenderTransformOrigin = new Point(0.5, 0.5),
            Child = new Image { Source = logo, Stretch = Stretch.Uniform },
        };

        if (Motion.Enabled)
        {
            logoScale = new ScaleTransform(1, 1);
            logoTile.RenderTransform = logoScale;
            var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
            var duration = TimeSpan.FromMilliseconds(1100);
            logoTile.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.90, 1.0, duration)
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = ease,
            });
            var scaleAnim = new DoubleAnimation(0.98, 1.02, duration)
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = ease,
            };
            logoScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
            logoScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);
        }

        var name = new TextBlock
        {
            Text = "VetPOS",
            FontSize = 24,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Ink),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 14, 0, 0),
        };
        var status = new TextBlock
        {
            Text = "Starting VetPOS…",
            FontSize = 14,
            Foreground = new SolidColorBrush(Muted),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 6, 0, 16),
        };
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);

        var progress = new ProgressBar
        {
            Maximum = 4,
            Value = 0.4,
            Height = 4,
            Width = 280,
            HorizontalAlignment = HorizontalAlignment.Center,
            BorderThickness = new Thickness(0),
            Foreground = new SolidColorBrush(Teal),
            Background = new SolidColorBrush(Track),
        };
        AutomationProperties.SetName(progress, "Startup steps completed");

        var body = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(32, 24, 32, 24),
        };
        body.Children.Add(logoTile);
        body.Children.Add(name);
        body.Children.Add(status);
        body.Children.Add(progress);

        var root = new DockPanel { Background = new SolidColorBrush(Surface) };
        var topBar = new Border { Height = 3, Background = new SolidColorBrush(Teal) };
        DockPanel.SetDock(topBar, Dock.Top);
        root.Children.Add(topBar);
        root.Children.Add(body);

        var window = new Window
        {
            Width = 440,
            Height = 268,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            Title = "VetPOS",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = true,
            Topmost = false,
            Background = new SolidColorBrush(Surface),
            BorderBrush = new SolidColorBrush(Line),
            BorderThickness = new Thickness(1),
            Content = root,
            Icon = new BitmapImage(new Uri("pack://application:,,,/VetPOS;component/Assets/vetpos.ico")),
        };
        window.Show();
        // The app closes with its main window: the loading window must never count as that.
        if (ReferenceEquals(Application.Current.MainWindow, window)) Application.Current.MainWindow = null;
        return new StartSplash(window, status, logoTile, logoScale, progress);
    }

    public void Status(string text, int completedSteps)
    {
        if (_closed) return;
        _status.Text = text;
        _progress.Value = completedSteps;
    }

    public void Close(TimeSpan fade)
    {
        if (_closed) return;
        _closed = true;
        _progress.Value = _progress.Maximum;
        _logoTile.BeginAnimation(UIElement.OpacityProperty, null);
        _logoScale?.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        _logoScale?.BeginAnimation(ScaleTransform.ScaleYProperty, null);
        if (fade <= TimeSpan.Zero || !Motion.Enabled)
        {
            _window.Close();
            return;
        }
        var anim = new DoubleAnimation(1, 0, fade);
        anim.Completed += (_, _) => _window.Close();
        _window.BeginAnimation(UIElement.OpacityProperty, anim);
    }

    /// <summary>
    /// Start-up failed: the loading window becomes an error page and waits until the person closes it.
    /// </summary>
    public Task ShowErrorAsync(string message, string reference, string logsFolder)
    {
        var done = new TaskCompletionSource();
        if (_closed) { done.SetResult(); return done.Task; }
        _logoTile.BeginAnimation(UIElement.OpacityProperty, null);
        _logoScale?.BeginAnimation(ScaleTransform.ScaleXProperty, null);
        _logoScale?.BeginAnimation(ScaleTransform.ScaleYProperty, null);
        _window.Height = 380;
        var icon = new Border
        {
            Width = 56, Height = 56, CornerRadius = new CornerRadius(28), Background = new SolidColorBrush(Color.FromRgb(0xFB, 0xE9, 0xE7)),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock { Text = "", FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 24, Foreground = new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        };
        var title = new TextBlock { Text = "VetPOS could not start", FontSize = 22, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(Ink), Margin = new Thickness(0, 14, 0, 6) };
        var body = new TextBlock { Text = message, FontSize = 14, TextWrapping = TextWrapping.Wrap, Foreground = new SolidColorBrush(Ink), LineHeight = 20 };
        var refText = new TextBlock { Text = $"Reference for support: {reference}", FontSize = 13, Foreground = new SolidColorBrush(Muted), Margin = new Thickness(0, 12, 0, 0) };
        var logs = new Button { Content = "Open logs folder", Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(0, 0, 8, 0) };
        logs.Click += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", $"\"{logsFolder}\"") { UseShellExecute = true }); }
            catch (System.ComponentModel.Win32Exception) { /* nothing more to do */ }
        };
        var close = new Button { Content = "Close", Padding = new Thickness(18, 6, 18, 6), IsDefault = true, IsCancel = true };
        close.Click += (_, _) => _window.Close();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
        buttons.Children.Add(logs);
        buttons.Children.Add(close);
        var page = new StackPanel { Margin = new Thickness(32, 28, 32, 24) };
        page.Children.Add(icon);
        page.Children.Add(title);
        page.Children.Add(new ScrollViewer { Content = body, MaxHeight = 150, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        page.Children.Add(refText);
        page.Children.Add(buttons);
        _window.Content = page;
        _window.Closed += (_, _) => done.TrySetResult();
        _closed = true;
        _window.Activate();
        return done.Task;
    }
}
