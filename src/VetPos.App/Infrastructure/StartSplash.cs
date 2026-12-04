using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;
using VetPos.App.DesignSystem;

namespace VetPos.App.Infrastructure;

/// <summary>The startup artboard, with progress driven by completed startup work.</summary>
public sealed class StartSplash
{
    private const double TrackWidth = 240;
    private const int TotalSteps = 4;

    private static readonly SolidColorBrush Surface = Brushes.White;
    private static readonly SolidColorBrush Backdrop = Brush(0xE9, 0xEE, 0xEC);
    private static readonly SolidColorBrush Ink = Brush(0x16, 0x23, 0x1F);
    private static readonly SolidColorBrush Muted = Brush(0x5B, 0x6B, 0x66);
    private static readonly SolidColorBrush StatusInk = Brush(0x33, 0x43, 0x3E);
    private static readonly SolidColorBrush Teal = Brush(0x0F, 0x76, 0x6E);
    private static readonly SolidColorBrush Line = Brush(0xDD, 0xE4, 0xE1);
    private static readonly SolidColorBrush Track = Brush(0xE3, 0xF2, 0xEF);
    private static readonly SolidColorBrush Footer = Brush(0x8A, 0x9A, 0x95);

    private readonly Window _window;
    private readonly Grid _root;
    private readonly TextBlock _status;
    private readonly TextBlock _shop;
    private readonly Border _progress;
    private readonly Image _logo;
    private readonly Storyboard? _motion;
    private bool _closed;

    private StartSplash(Window window, Grid root, TextBlock status, TextBlock shop, Border progress, Image logo, Storyboard? motion)
    {
        _window = window;
        _root = root;
        _status = status;
        _shop = shop;
        _progress = progress;
        _logo = logo;
        _motion = motion;
    }

    public static StartSplash Show()
    {
        var (root, status, shop, progress, logo, motion) = CreateCard();
        var window = new Window
        {
            Width = 600,
            Height = 400,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            Title = "VetPOS",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = true,
            Content = root,
            Icon = new BitmapImage(new Uri("pack://application:,,,/VetPOS;component/Assets/vetpos.ico")),
        };
        motion?.Begin(root, isControllable: true);
        window.Show();
        // The splash must not become the lifetime owner of the main window.
        if (ReferenceEquals(Application.Current.MainWindow, window)) Application.Current.MainWindow = null;
        return new StartSplash(window, root, status, shop, progress, logo, motion);
    }

    internal static FrameworkElement CreateOverlay()
    {
        var (root, status, shop, _, logo, motion) = CreateCard(indeterminate: true);
        status.SetBinding(TextBlock.TextProperty, new Binding("LoadingText"));
        shop.SetBinding(TextBlock.TextProperty, new Binding("Screen.ShopName") { FallbackValue = "" });
        logo.SetBinding(Image.SourceProperty, new Binding("ShopLogo") { TargetNullValue = logo.Source });
        if (motion is not null)
            root.IsVisibleChanged += (_, _) =>
            {
                if (root.IsVisible) motion.Begin(root, isControllable: true);
                else motion.Remove(root);
            };
        return root;
    }

    private static (Grid Root, TextBlock Status, TextBlock Shop, Border Progress, Image Logo, Storyboard? Motion) CreateCard(bool indeterminate = false)
    {
        var motion = Motion.Enabled ? new Storyboard() : null;
        var mark = new Grid { Width = 64, Height = 64 };
        if (motion is not null)
        {
            AddRing(mark, motion, TimeSpan.Zero);
            AddRing(mark, motion, TimeSpan.FromMilliseconds(900));
        }

        var logo = new Image
        {
            Source = new BitmapImage(new Uri("pack://application:,,,/VetPOS;component/Assets/vetpos-256.png")),
            Stretch = Stretch.Uniform,
        };
        mark.Children.Add(new Border
        {
            Background = Surface,
            BorderBrush = Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(20),
            Padding = new Thickness(6),
            Child = logo,
        });

        var name = Label("VetPOS", 22, Ink);
        name.FontWeight = FontWeights.Bold;
        name.Margin = new Thickness(0, 16, 0, 0);
        var shop = Label("", 12, Muted);
        shop.Height = 17;
        shop.Margin = new Thickness(0, 1, 0, 0);
        shop.TextTrimming = TextTrimming.CharacterEllipsis;
        shop.MaxWidth = 360;

        var track = new Border
        {
            Width = TrackWidth,
            Height = 5,
            Margin = new Thickness(0, 22, 0, 0),
            Background = Track,
            CornerRadius = new CornerRadius(3),
        };
        var progress = new Border
        {
            Width = indeterminate ? TrackWidth : TrackWidth * 0.04,
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = indeterminate ? Track : Teal,
            CornerRadius = new CornerRadius(3),
        };
        track.Child = progress;
        if (motion is not null) AddProgressShine(progress, motion, indeterminate ? Teal.Color : Colors.White);

        var status = Label("Starting VetPOS…", 13, StatusInk);
        status.Margin = new Thickness(0, 12, 0, 0);
        status.Height = 20;
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);

        var dots = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 6, 0, 0),
        };
        for (var i = 0; i < 3; i++)
        {
            var dot = new Border
            {
                Width = 5,
                Height = 5,
                Margin = new Thickness(2, 0, 2, 0),
                CornerRadius = new CornerRadius(3),
                Background = Teal,
                Opacity = motion is null ? 1 : 0.25,
            };
            dots.Children.Add(dot);
            if (motion is not null)
            {
                var pulse = new DoubleAnimation(0.25, 1, TimeSpan.FromMilliseconds(600))
                {
                    AutoReverse = true,
                    BeginTime = TimeSpan.FromMilliseconds(i * 200),
                    RepeatBehavior = RepeatBehavior.Forever,
                };
                AddAnimation(motion, dot, UIElement.OpacityProperty, pulse);
            }
        }

        var body = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        body.Children.Add(mark);
        body.Children.Add(name);
        body.Children.Add(shop);
        body.Children.Add(track);
        body.Children.Add(status);
        body.Children.Add(dots);

        var footer = Label($"Works without internet · {App.VersionLabel}", 11, Footer);
        footer.VerticalAlignment = VerticalAlignment.Bottom;
        footer.Margin = new Thickness(0, 0, 0, 12);

        var card = new Border
        {
            Width = 440,
            Height = 280,
            Background = Surface,
            BorderBrush = Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(20),
            Child = new Grid { Children = { body, footer } },
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        if (motion is not null)
            card.Effect = new DropShadowEffect { BlurRadius = 32, ShadowDepth = 12, Color = Ink.Color, Opacity = 0.18 };

        var root = new Grid
        {
            Background = Backdrop,
            Children = { card },
        };
        TextElement.SetFontFamily(root, new FontFamily("pack://application:,,,/VetPOS;component/Assets/Fonts/#Inter, Segoe UI"));
        return (root, status, shop, progress, logo, motion);
    }

    private static SolidColorBrush Brush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    private static TextBlock Label(string text, double fontSize, Brush foreground) => new()
    {
        Text = text,
        FontSize = fontSize,
        Foreground = foreground,
        HorizontalAlignment = HorizontalAlignment.Center,
    };

    private static void AddProgressShine(Border progress, Storyboard motion, Color color)
    {
        const double shineWidth = TrackWidth * 0.4;
        var highlight = Color.FromArgb(153, color.R, color.G, color.B);
        var clear = Color.FromArgb(0, color.R, color.G, color.B);
        var gradient = new LinearGradientBrush(
            new GradientStopCollection { new(clear, 0), new(highlight, 0.5), new(clear, 1) },
            new Point(0, 0.5), new Point(1, 0.5));
        gradient.Freeze();
        var offset = new TranslateTransform(-shineWidth, 0);
        var shine = new Border
        {
            Width = shineWidth,
            Height = 5,
            Background = gradient,
            RenderTransform = offset,
        };
        var lane = new System.Windows.Controls.Canvas { ClipToBounds = true };
        lane.Children.Add(shine);
        progress.Child = lane;
        AddAnimation(motion, offset, TranslateTransform.XProperty,
            new DoubleAnimation(-shineWidth, TrackWidth, TimeSpan.FromMilliseconds(1400))
            {
                RepeatBehavior = RepeatBehavior.Forever,
            });
    }

    private static void AddRing(Grid mark, Storyboard motion, TimeSpan delay)
    {
        var scale = new ScaleTransform(0.9, 0.9);
        var ring = new Border
        {
            BorderBrush = Teal,
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(22),
            RenderTransform = scale,
            RenderTransformOrigin = new Point(0.5, 0.5),
            Opacity = 0,
        };
        mark.Children.Add(ring);
        DoubleAnimation Wave(double from, double to) => new(from, to, TimeSpan.FromMilliseconds(1800))
        {
            BeginTime = delay,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
        };
        AddAnimation(motion, ring, UIElement.OpacityProperty, Wave(0.55, 0));
        AddAnimation(motion, scale, ScaleTransform.ScaleXProperty, Wave(0.9, 1.7));
        AddAnimation(motion, scale, ScaleTransform.ScaleYProperty, Wave(0.9, 1.7));
    }

    private static void AddAnimation(Storyboard storyboard, DependencyObject target, DependencyProperty property, DoubleAnimation animation)
    {
        Storyboard.SetTarget(animation, target);
        Storyboard.SetTargetProperty(animation, new PropertyPath(property));
        storyboard.Children.Add(animation);
    }

    public void Status(string text, int completedSteps)
    {
        if (_closed) return;
        _status.Text = text;
        var step = Math.Clamp(completedSteps, 0, TotalSteps);
        _progress.Width = TrackWidth * step / TotalSteps;
        AutomationProperties.SetName(_status, $"{text} {step} of {TotalSteps} steps complete.");
        if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            UIElementAutomationPeer.CreatePeerForElement(_status)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    public async Task LoadShopLogoAsync(LogoService logos)
    {
        var image = await Task.Run(logos.Load);
        if (_closed || image is null) return;
        _logo.Source = image;
        _window.Icon = image;
    }

    public void SetShopName(string name)
    {
        if (!_closed) _shop.Text = name;
    }

    public void Close(TimeSpan fade)
    {
        if (_closed) return;
        _closed = true;
        _progress.Width = TrackWidth;
        _motion?.Remove(_root);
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
        _motion?.Remove(_root);
        _window.Width = 440;
        _window.Background = Surface;
        _window.Height = 380;
        var icon = new Border
        {
            Width = 56, Height = 56, CornerRadius = new CornerRadius(28), Background = new SolidColorBrush(Color.FromRgb(0xFE, 0xE2, 0xE2)),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new TextBlock { Text = "", FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 24, Foreground = new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        };
        var title = new TextBlock { Text = "VetPOS could not start", FontSize = 22, FontWeight = FontWeights.SemiBold, Foreground = Ink, Margin = new Thickness(0, 14, 0, 6) };
        var body = new TextBlock { Text = message, FontSize = 14, TextWrapping = TextWrapping.Wrap, Foreground = Ink, LineHeight = 20 };
        var refText = new TextBlock { Text = $"Reference for support: {reference}", FontSize = 14, Foreground = Muted, Margin = new Thickness(0, 12, 0, 0) };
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
