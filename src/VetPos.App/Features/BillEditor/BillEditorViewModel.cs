using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using VetPos.App.DesignSystem.Controls;
using VetPos.App.Infrastructure;
using VetPos.Core.Infrastructure;
using VetPos.Core.Rules;
using VetPos.Core.Settings;
using VetPos.Data.Services;
using VetPos.Printing;

namespace VetPos.App.Features.BillEditor;

/// <summary>One printed line in the live preview.</summary>
public sealed record PreviewLine(
    string Text,
    PieceAlign Align,
    bool Bold,
    TextSize Size,
    bool Underline,
    bool Invert,
    string Kind,
    string PieceId,
    bool IsSelected,
    LogoSize LogoSize = LogoSize.Medium)
{
    public double ScaleX => Size is TextSize.Large or TextSize.Wide ? 2 : 1;
    public double ScaleY => Size is TextSize.Large or TextSize.Tall ? 2 : 1;
    public bool LogoOnLeft => Align != PieceAlign.Right;
    public double LogoPreviewHeight => LogoSize switch { LogoSize.Small => 38, LogoSize.Large => 76, _ => 56 };
}

public sealed record PieceTypeOption(PieceType Type, string Label, string Hint)
{
    public string Icon => Type switch
    {
        PieceType.Text => "\uE8D2",
        PieceType.Pair => "\uE8A0",
        PieceType.Logo => "\uE722",
        PieceType.Divider => "\uE738",
        PieceType.Space => "\uE76F",
        PieceType.Items => "\uE8FD",
        PieceType.Totals => "\uE8EF",
        PieceType.Payments => "\uE8C7",
        PieceType.ItemCount => "\uE8CB",
        PieceType.Savings => "\uE8EC",
        PieceType.Barcode => "\uEE6F",
        PieceType.Qr => "\uED14",
        _ => "\uE70F",
    };
}

public sealed record EditorChat(bool FromUser, string Text);

public sealed record IssueView(ReceiptIssue Issue)
{
    public string Level => Issue.Level.ToString();
    public string Message => Issue.Message;
    public string? FixLabel => Issue.FixLabel;
}

public sealed record SavedTemplate(string Name, string DesignJson);

public sealed partial class BillEditorViewModel : PageViewModel, IDisposable
{
    private readonly SettingsService _settings;
    private readonly SaleService _sales;
    private readonly PrintService _printer;
    private readonly LogoService _logo;
    private readonly BillDesignHistoryService _historyService;
    private readonly AppPaths _paths;
    private readonly VetPos.AI.ReceiptAssistant _ai;
    private readonly DispatcherTimer _snapshotTimer;
    private readonly DispatcherTimer _draftTimer;
    private readonly List<string> _history = [];
    private int _historyAt = -1;
    private string _savedJson = "";
    private ReceiptData _data = ReceiptData.Sample();

    public BillEditorViewModel(
        Ui ui,
        SettingsService settings,
        SaleService sales,
        PrintService printer,
        LogoService logo,
        BillDesignHistoryService historyService,
        AppPaths paths,
        VetPos.AI.ReceiptAssistant ai) : base(ui)
    {
        _ai = ai;
        _settings = settings;
        _sales = sales;
        _printer = printer;
        _logo = logo;
        _historyService = historyService;
        _paths = paths;
        _snapshotTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _snapshotTimer.Tick += (_, _) => { _snapshotTimer.Stop(); Snapshot(); };
        _draftTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(10) };
        _draftTimer.Tick += async (_, _) => await AutosaveDraftAsync();
        _logo.Changed += OnLogoChanged;
    }

    private void OnLogoChanged(object? sender, EventArgs e)
    {
        LogoImage = _logo.Load();
        Render();
    }

    public void Dispose()
    {
        _snapshotTimer.Stop();
        _draftTimer.Stop();
        _logo.Changed -= OnLogoChanged;
    }

    public ReceiptDesign Design { get; private set; } = ReceiptTemplates.Classic();
    public ObservableCollection<ReceiptPiece> Pieces { get; } = [];
    public ObservableCollection<PreviewLine> Preview { get; } = [];
    public ObservableCollection<IssueView> Issues { get; } = [];
    public ObservableCollection<string> Templates { get; } = new(ReceiptTemplates.All.Select(t => t.Name));
    public IReadOnlyList<PieceTypeOption> PieceTypes { get; } = ReceiptFields.PieceInfo.Select(p => new PieceTypeOption(p.Key, p.Value.Label, p.Value.Hint)).ToList();
    public IReadOnlyList<KeyValuePair<string, string>> Fields { get; } = ReceiptFields.All.ToList();
    public IReadOnlyList<PieceAlign> Aligns { get; } = Enum.GetValues<PieceAlign>();
    public IReadOnlyList<TextSize> Sizes { get; } = Enum.GetValues<TextSize>();
    public IReadOnlyList<KeyValuePair<DividerStyle, string>> DividerStyles { get; } =
    [
        new(DividerStyle.Solid, "Solid"),
        new(DividerStyle.Dashed, "Dashed"),
        new(DividerStyle.Dotted, "Dotted"),
        new(DividerStyle.DoubleLine, "Double"),
        new(DividerStyle.Stars, "Stars")
    ];
    public IReadOnlyList<PrintWhen> Whens { get; } = Enum.GetValues<PrintWhen>();
    public IReadOnlyList<ItemLayout> Layouts { get; } = Enum.GetValues<ItemLayout>();
    public IReadOnlyList<QrSize> QrSizes { get; } = Enum.GetValues<QrSize>();
    public IReadOnlyList<LogoLayout> LogoLayouts { get; } = Enum.GetValues<LogoLayout>();
    public IReadOnlyList<LogoSize> LogoSizes { get; } = Enum.GetValues<LogoSize>();
    public IReadOnlyList<int> PairRatios { get; } = [50, 70];

    private readonly List<SavedTemplate> _customTemplates = [];

    [ObservableProperty] private ReceiptPiece? _selected;
    [ObservableProperty] private string _shopName = "";
    [ObservableProperty] private string _shopAddress = "";
    [ObservableProperty] private string _shopPhone = "";
    [ObservableProperty] private string _shopEmail = "";
    [ObservableProperty] private string _headerText = "";
    [ObservableProperty] private string _footerText = "";
    [ObservableProperty] private bool _narrow;
    [ObservableProperty] private bool _useLatestBill;
    [ObservableProperty] private bool _isDirty;
    [ObservableProperty] private ImageSource? _logoImage;
    [ObservableProperty] private string _paperLength = "";
    [ObservableProperty] private string _aiRequest = "";
    [ObservableProperty] private bool _aiBusy;
    [ObservableProperty] private string? _aiReply;
    [ObservableProperty] private double _zoom = 1.25;
    [ObservableProperty] private bool _printerView;
    [ObservableProperty] private string _printerText = "";
    [ObservableProperty] private int _seriousIssues;

    // Paper & whole-bill defaults (synced with PrinterSettings & ReceiptDesign)
    [ObservableProperty] private bool _autoCut = true;
    [ObservableProperty] private bool _openDrawer;
    [ObservableProperty] private int _copies = 1;
    [ObservableProperty] private int _marginLeft;
    [ObservableProperty] private int _marginRight;
    [ObservableProperty] private int _marginTop;
    [ObservableProperty] private int _marginBottom;
    [ObservableProperty] private bool _showCopyMark = true;

    // Safety, recovery & AI preview
    [ObservableProperty] private bool _hasEmptyDesign;
    [ObservableProperty] private string? _validationError;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPendingAi))]
    private ReceiptDesign? _pendingAiDesign;
    [ObservableProperty] private string? _pendingAiSummary;
    [ObservableProperty] private bool _hasPendingDraft;

    public bool HasPendingAi => PendingAiDesign is not null;
    public bool HasValidationError => !string.IsNullOrEmpty(ValidationError);

    public ObservableCollection<EditorChat> AiChat { get; } = [];
    public string ZoomText => $"{Zoom * 100:0}%";

    private string DraftFile => Path.Combine(_paths.Root, "receipt-draft.json");
    private string CustomTemplatesFile => Path.Combine(_paths.Root, "receipt-templates.json");

    partial void OnZoomChanged(double value) => OnPropertyChanged(nameof(ZoomText));
    partial void OnValidationErrorChanged(string? value) => OnPropertyChanged(nameof(HasValidationError));

    [RelayCommand]
    private void ZoomBy(string step) => Zoom = Math.Clamp(Math.Round(Zoom + double.Parse(step, System.Globalization.CultureInfo.InvariantCulture), 2), 0.75, 2.5);

    [RelayCommand]
    private void ClearSelection() => Selected = null;

    [ObservableProperty] private bool _expandAiChat;

    [RelayCommand]
    private void ToggleExpandAiChat() => ExpandAiChat = !ExpandAiChat;

    public IReadOnlyList<string> AiExamples { get; } =
    [
        "Put the logo on the left and shop name next to it",
        "Make the total big",
        "Add our WhatsApp 0771234567 as a QR at the bottom",
        "Add a centered dotted line above the total at half width",
        "Use a full-width double line above the total",
        "Save paper",
        "Use the modern design"
    ];

    private string? _aiBaseDesign;

    /// <summary>
    /// Checks the AI setting first. Applies AI patches to a COPY, validates, and shows a preview
    /// with Apply and Discard. Nothing changes until the user clicks Apply.
    /// </summary>

    [RelayCommand]
    private async Task AskAi(string? request)
    {
        request = (request ?? AiRequest).Trim();
        if (request.Length == 0 || AiBusy) return;
        AiBusy = true;
        AiReply = null;
        AiChat.Add(new EditorChat(true, request));
        try
        {
            var aiSettings = await _settings.GetAsync<AiSettings>(AiSettings.Key);
            if (!aiSettings.Enabled)
            {
                var offMsg = "AI is switched off. The owner can switch it on in Settings → AI.";
                AiReply = offMsg;
                AiChat.Add(new EditorChat(false, offMsg));
                return;
            }

            var baseline = BuildCurrentDesignCopy();
            var baselineJson = baseline.ToJson();
            var workingCopy = _aiBaseDesign == baselineJson && PendingAiDesign is { } pending ? pending.Clone() : baseline;
            var selectedId = Selected?.Id;
            var answer = await Task.Run(() => _ai.AskAsync(request, workingCopy, Ui.Session.Actor, selectedPieceId: selectedId));
            if (BuildCurrentDesignCopy().ToJson() != baselineJson)
            {
                AiReply = "The design changed while AI was working. Ask again to use the latest version.";
                AiChat.Add(new EditorChat(false, AiReply));
                return;
            }
            if (answer.Changes.Count > 0)
            {
                var check = ReceiptCheck.Validate(answer.Design);
                if (!check.IsValid)
                {
                    var blocked = $"That change would break your bill, so I did not apply it. ({check.Reason})";
                    AiReply = blocked;
                    AiChat.Add(new EditorChat(false, blocked));
                    return;
                }
                _aiBaseDesign = baselineJson;
                PendingAiDesign = answer.Design;
                PendingAiSummary = string.Join(" · ", answer.Changes);
                Render();
                AiReply = answer.Reply + "  Preview shown — click Apply or Discard.";
            }
            else
            {
                AiReply = answer.Reply;
            }
            AiChat.Add(new EditorChat(false, AiReply));
            AiRequest = "";
        }
        catch (VetPos.AI.AiUnavailableException ex)
        {
            AiReply = ex.Message;
            AiChat.Add(new EditorChat(false, ex.Message));
        }
        catch (PosException ex)
        {
            AiReply = ex.Message;
            AiChat.Add(new EditorChat(false, ex.Message));
        }
        catch (Exception ex)
        {
            var reference = ErrorHandling.NewReference();
            Microsoft.Extensions.Logging.LoggerExtensions.LogError(Ui.Logger, ex, "Receipt AI failed {Reference}", reference);
            AiReply = $"Something went wrong ({reference}).";
            AiChat.Add(new EditorChat(false, AiReply));
        }
        finally
        {
            AiBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApplyAi()
    {
        if (PendingAiDesign is not { } applied || AiBusy) return;
        if (_aiBaseDesign != BuildCurrentDesignCopy().ToJson())
        {
            DiscardAi();
            Ui.Toasts.Show("The design changed after this preview. Ask AI again to use the latest version.", ToastKind.Info);
            return;
        }
        var check = ReceiptCheck.Validate(applied);
        if (!check.IsValid)
        {
            Ui.Toasts.Show($"That change would break your bill, so I did not apply it. ({check.Reason})", ToastKind.Error);
            return;
        }
        await SaveSnapshotSafeAsync("Before AI edit");
        if (!ReferenceEquals(PendingAiDesign, applied)) return;
        if (_aiBaseDesign != BuildCurrentDesignCopy().ToJson())
        {
            DiscardAi();
            Ui.Toasts.Show("The design changed after this preview. Ask AI again to use the latest version.", ToastKind.Info);
            return;
        }
        Snapshot();
        var summary = PendingAiSummary;
        PendingAiDesign = null;
        PendingAiSummary = null;
        _aiBaseDesign = null;
        LoadExact(applied.ToJson());
        Commit();
        await SaveSnapshotSafeAsync($"AI: {summary}");
        Ui.Toasts.Show("AI changes applied to the editor. Press Save to keep on receipts.");
    }

    [RelayCommand]
    private void DiscardAi()
    {
        if (PendingAiDesign is null) return;
        PendingAiDesign = null;
        PendingAiSummary = null;
        _aiBaseDesign = null;
        Render();
        Ui.Toasts.Show("AI preview discarded. Design unchanged.", ToastKind.Info);
    }

    public bool CanUndo => _historyAt > 0;
    public bool CanRedo => _historyAt < _history.Count - 1;

    public override Task OnShownAsync() => LoadAsync(async () =>
    {
        LoadCustomTemplates();
        if (_history.Count > 0)
        {
            if (!_draftTimer.IsEnabled) _draftTimer.Start();
            return;
        }
        var shop = await _settings.GetAsync<ShopSettings>(ShopSettings.Key);
        ShopName = shop.Name;
        ShopAddress = shop.Address;
        ShopPhone = shop.Phone;
        ShopEmail = shop.Email;

        var raw = await _settings.GetRawAsync(ReceiptDesign.SettingsKey);
        var initial = string.IsNullOrWhiteSpace(raw) ? ReceiptTemplates.Classic() : ReceiptDesign.FromJsonExact(raw);
        LoadExact(initial.ToJson());
        _savedJson = CurrentJson();
        IsDirty = false;

        var printer = await _settings.GetAsync<PrinterSettings>(PrinterSettings.Key);
        Narrow = printer.CharsPerLine < 40;
        AutoCut = printer.AutoCut;
        OpenDrawer = printer.OpenDrawerOnCash;
        Copies = printer.Copies;
        LogoImage = _logo.Load();
        Snapshot();
        CheckForDraft();
        _draftTimer.Start();
    });

    private void CheckForDraft()
    {
        try
        {
            if (!File.Exists(DraftFile)) { HasPendingDraft = false; return; }
            var draftJson = File.ReadAllText(DraftFile);
            HasPendingDraft = !string.IsNullOrWhiteSpace(draftJson) && draftJson != Design.ToJson();
        }
        catch (IOException)
        {
            HasPendingDraft = false;
        }
    }

    [RelayCommand]
    private void RestoreDraft()
    {
        try
        {
            if (!File.Exists(DraftFile)) { HasPendingDraft = false; return; }
            var draftJson = File.ReadAllText(DraftFile);
            Snapshot();
            LoadExact(draftJson);
            Commit();
            HasPendingDraft = false;
            Ui.Toasts.Show("Unsaved receipt changes restored.");
        }
        catch (IOException ex)
        {
            Ui.Toasts.Show("Could not read the saved draft: " + ex.Message, ToastKind.Error);
        }
    }

    [RelayCommand]
    private void DiscardDraft()
    {
        DeleteDraftFile();
        HasPendingDraft = false;
    }

    private void DeleteDraftFile()
    {
        try { if (File.Exists(DraftFile)) File.Delete(DraftFile); }
        catch (IOException) { /* harmless */ }
    }

    private async Task AutosaveDraftAsync()
    {
        if (!IsDirty || HasPendingAi) return;
        try
        {
            var json = BuildCurrentDesignCopy().ToJson();
            await Task.Run(() => File.WriteAllText(DraftFile, json));
        }
        catch (IOException) { /* non-fatal */ }
    }

    /// <summary>Loads any design JSON exactly without substituting Classic on empty designs.</summary>
    internal void LoadExact(string json)
    {
        Design = ReceiptDesign.FromJsonExact(json);
        var keep = Selected?.Id;
        Pieces.Clear();
        foreach (var p in Design.Pieces) Pieces.Add(p);
        HeaderText = Design.HeaderText;
        FooterText = Design.FooterText;
        MarginLeft = Design.MarginLeft;
        MarginRight = Design.MarginRight;
        MarginTop = Design.MarginTop;
        MarginBottom = Design.MarginBottom;
        ShowCopyMark = Design.ShowCopyMark;
        Selected = Pieces.FirstOrDefault(p => p.Id == keep) ?? Pieces.FirstOrDefault();
        Render();
    }

    private ReceiptDesign BuildCurrentDesignCopy()
    {
        var copy = new ReceiptDesign
        {
            Pieces = Pieces.Select(p => { var c = p.Clone(); c.Id = p.Id; return c; }).ToList(),
            HeaderText = HeaderText,
            FooterText = FooterText,
            MarginLeft = MarginLeft,
            MarginRight = MarginRight,
            MarginTop = MarginTop,
            MarginBottom = MarginBottom,
            ShowCopyMark = ShowCopyMark,
            BaseFontSize = Design.BaseFontSize,
            DefaultFont = Design.DefaultFont,
        };
        return copy;
    }

    private string CurrentJson()
    {
        SyncDesignFromFields();
        return Design.ToJson() + "|" + ShopName + "|" + ShopAddress + "|" + ShopPhone + "|" + ShopEmail;
    }

    private void SyncDesignFromFields()
    {
        Design.Pieces = [.. Pieces];
        Design.HeaderText = HeaderText;
        Design.FooterText = FooterText;
        Design.MarginLeft = MarginLeft;
        Design.MarginRight = MarginRight;
        Design.MarginTop = MarginTop;
        Design.MarginBottom = MarginBottom;
        Design.ShowCopyMark = ShowCopyMark;
    }

    /// <summary>Called by the view whenever any option changes.</summary>
    public void Changed()
    {
        Render();
        _snapshotTimer.Stop();
        _snapshotTimer.Start();
    }

    partial void OnSelectedChanged(ReceiptPiece? value)
    {
        OnPropertyChanged(nameof(CanAlignLayer));
        OnPropertyChanged(nameof(LayerAlignment));
        Render();
    }
    partial void OnHeaderTextChanged(string value) => Changed();
    partial void OnFooterTextChanged(string value) => Changed();
    partial void OnShopNameChanged(string value) => Changed();
    partial void OnShopAddressChanged(string value) => Changed();
    partial void OnShopPhoneChanged(string value) => Changed();
    partial void OnShopEmailChanged(string value) => Changed();
    partial void OnNarrowChanged(bool value) => Render();
    partial void OnMarginLeftChanged(int value) => Changed();
    partial void OnMarginRightChanged(int value) => Changed();
    partial void OnMarginTopChanged(int value) => Changed();
    partial void OnMarginBottomChanged(int value) => Changed();
    partial void OnShowCopyMarkChanged(bool value) => Changed();

    async partial void OnUseLatestBillChanged(bool value)
    {
        _data = ReceiptData.Sample();
        if (value)
        {
            var id = await _sales.LastSaleIdAsync(Ui.Session.Actor.Id);
            var sale = id is null ? null : await _sales.GetAsync(id.Value);
            if (sale is null) Ui.Toasts.Show("There is no bill yet; showing a sample.", ToastKind.Info);
            else _data = await _printer.DataForAsync(sale, false);
        }
        Render();
    }

    private void Render()
    {
        SyncDesignFromFields();
        HasEmptyDesign = Pieces.Count == 0;
        var active = PendingAiDesign ?? Design;
        var validation = ReceiptCheck.Validate(active);
        ValidationError = validation.IsValid ? null : validation.Reason;

        var data = _data with { ShopName = ShopName, ShopAddress = ShopAddress, ShopPhone = ShopPhone, ShopEmail = ShopEmail };
        var doc = ReceiptRenderer.Render(active, data, Narrow ? 32 : 48, _logo.HasLogo || PendingAiDesign is not null, 2, cut: false);
        Preview.Clear();
        foreach (var op in doc.Ops)
        {
            var selId = op switch { TextOp t => t.PieceId, LogoOp l => l.PieceId, LogoRowOp r => r.PieceId, BarcodeOp b => b.PieceId, QrOp q => q.PieceId, _ => "" };
            var sel = selId == Selected?.Id;
            Preview.Add(op switch
            {
                TextOp t => new PreviewLine(t.Text, t.Align, t.Bold, t.Size, t.Underline, t.Invert, "text", t.PieceId, sel),
                LogoOp l => new PreviewLine("", l.Align, false, TextSize.Normal, false, false, "logo", l.PieceId, sel, l.LogoSize),
                LogoRowOp r => new PreviewLine(r.Text, r.LogoSide, r.Bold, r.TextSize, false, false, "logorow", r.PieceId, sel, r.LogoSize),
                BarcodeOp b => new PreviewLine(b.Value, b.Align, false, TextSize.Normal, false, false, "barcode", b.PieceId, sel),
                QrOp q => new PreviewLine(q.Value, q.Align, false, TextSize.Normal, false, false, "qr", q.PieceId, sel),
                FeedOp f => new PreviewLine(string.Join("\n", Enumerable.Repeat(" ", Math.Max(1, f.Lines))), PieceAlign.Left, false, TextSize.Normal, false, false, "text", "", false),
                _ => new PreviewLine("", PieceAlign.Left, false, TextSize.Normal, false, false, "text", "", false),
            });
        }
        PaperLength = $"About {doc.EstimatedLengthMm / 10.0:0.#} cm of paper";
        PrinterText = ReceiptRenderer.ToText(doc);
        Issues.Clear();
        foreach (var i in ReceiptCheck.Check(active, Narrow ? 32 : 48)) Issues.Add(new IssueView(i));
        SeriousIssues = Issues.Count(i => i.Issue.Level == IssueLevel.Error);
        IsDirty = CurrentJson() != _savedJson;
    }

    private void Snapshot()
    {
        SyncDesignFromFields();
        var json = Design.ToJson();
        if (_historyAt >= 0 && _history[_historyAt] == json) return;
        _history.RemoveRange(_historyAt + 1, _history.Count - _historyAt - 1);
        _history.Add(json);
        if (_history.Count > 100) _history.RemoveAt(0);
        _historyAt = _history.Count - 1;
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    [RelayCommand]
    private void Undo()
    {
        _snapshotTimer.Stop();
        SyncDesignFromFields();
        var current = Design.ToJson();
        if (_historyAt >= 0 && _history[_historyAt] != current) Snapshot();
        if (!CanUndo) return;
        _historyAt--;
        LoadExact(_history[_historyAt]);
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    [RelayCommand]
    private void Redo()
    {
        if (!CanRedo) return;
        _historyAt++;
        LoadExact(_history[_historyAt]);
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    private void Commit()
    {
        Render();
        Snapshot();
    }

    [RelayCommand]
    private void Add(PieceType type)
    {
        var piece = type switch
        {
            PieceType.Text => new ReceiptPiece { Type = type, Text = "New text" },
            PieceType.Pair => new ReceiptPiece { Type = type, Text = "Bill: {bill_no}", Right = "{date}" },
            PieceType.Qr => new ReceiptPiece { Type = type, Value = "https://wa.me/94771234567" },
            PieceType.Signature => new ReceiptPiece { Type = type, Text = "Customer signature" },
            _ => new ReceiptPiece { Type = type },
        };
        var at = Selected is null ? Pieces.Count : Pieces.IndexOf(Selected) + 1;
        Pieces.Insert(at, piece);
        Selected = piece;
        Commit();
    }

    public bool CanAlignLayer => Selected?.Type is PieceType.Text or PieceType.Logo or PieceType.Divider or PieceType.Barcode or PieceType.Qr;
    public PieceAlign? LayerAlignment => Selected?.Type switch
    {
        PieceType.Barcode => Selected.BarcodeAlign,
        PieceType.Qr => Selected.QrAlign,
        _ when CanAlignLayer => Selected?.Align,
        _ => null
    };

    [RelayCommand]
    private void AlignLayer(PieceAlign alignment)
    {
        if (!CanAlignLayer || Selected is not { } piece || LayerAlignment == alignment) return;
        switch (piece.Type)
        {
            case PieceType.Barcode: piece.BarcodeAlign = alignment; break;
            case PieceType.Qr: piece.QrAlign = alignment; break;
            default: piece.Align = alignment; break;
        }
        OnPropertyChanged(nameof(LayerAlignment));
        Commit();
    }

    [RelayCommand]
    private void AddRequired(string what) =>
        Add(string.Equals(what, "Totals", StringComparison.OrdinalIgnoreCase) ? PieceType.Totals : PieceType.Items);

    [RelayCommand]
    private void Move(string direction)
    {
        if (Selected is not { Locked: false } p) return;
        var i = Pieces.IndexOf(p);
        var j = direction == "up" ? i - 1 : i + 1;
        if (j < 0 || j >= Pieces.Count) return;
        Pieces.Move(i, j);
        Selected = p;
        Commit();
    }

    public void MovePieceTo(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= Pieces.Count || toIndex < 0 || toIndex >= Pieces.Count || fromIndex == toIndex) return;
        var item = Pieces[fromIndex];
        if (item.Locked) return;
        Pieces.Move(fromIndex, toIndex);
        Selected = item;
        Commit();
    }

    [RelayCommand]
    private void Remove()
    {
        if (Selected is not { Locked: false } p) return;
        var i = Pieces.IndexOf(p);
        Pieces.Remove(p);
        Selected = Pieces.Count == 0 ? null : Pieces[Math.Min(i, Pieces.Count - 1)];
        Commit();
    }

    [RelayCommand]
    private void Duplicate()
    {
        if (Selected is not { } p) return;
        var copy = p.Clone();
        Pieces.Insert(Pieces.IndexOf(p) + 1, copy);
        Selected = copy;
        Commit();
    }

    [RelayCommand]
    private void ToggleHidden(ReceiptPiece? piece)
    {
        piece ??= Selected;
        if (piece is null) return;
        piece.Hidden = !piece.Hidden;
        var i = Pieces.IndexOf(piece);
        Pieces[i] = piece; // refresh the row
        Selected = piece;
        Commit();
    }

    [RelayCommand]
    private void InsertField(string field)
    {
        if (Selected is null || Selected.Type is not (PieceType.Text or PieceType.Pair or PieceType.Signature or PieceType.Logo)) return;
        Selected.Text += "{" + field + "}";
        var p = Selected;
        Selected = null;
        Selected = p;
        Commit();
    }

    [RelayCommand]
    private void RestoreDefault()
    {
        PendingAiDesign = null;
        PendingAiSummary = null;
        var t = ReceiptTemplates.Classic();
        t.HeaderText = HeaderText;
        t.FooterText = FooterText;
        LoadExact(t.ToJson());
        Commit();
        Ui.Toasts.Show("Default Classic design restored.");
    }

    [RelayCommand]
    private async Task ResetToClassic()
    {
        if (!await Ui.Dialogs.ConfirmAsync("Reset to Classic?", "Your current layout is replaced with the built-in Classic design. You can undo with Ctrl+Z.", "Reset to Classic"))
            return;
        await SaveSnapshotSafeAsync("Before reset to Classic");
        RestoreDefault();
    }

    [RelayCommand]
    private async Task ApplyTemplate(string name)
    {
        if (!await Ui.Dialogs.ConfirmAsync($"Use the {name} design?", "Your pieces are replaced. You can undo with Ctrl+Z.", "Use design")) return;
        var builtIn = ReceiptTemplates.All.FirstOrDefault(x => x.Name == name);
        ReceiptDesign t;
        if (builtIn.Build is not null)
        {
            t = builtIn.Build();
            t.HeaderText = HeaderText;
            t.FooterText = FooterText;
        }
        else
        {
            var custom = _customTemplates.FirstOrDefault(x => x.Name == name);
            if (custom is null) return;
            t = ReceiptDesign.FromJsonExact(custom.DesignJson);
        }
        LoadExact(t.ToJson());
        Commit();
    }

    [RelayCommand]
    private async Task SaveAsTemplate()
    {
        SyncDesignFromFields();
        var check = ReceiptCheck.Validate(Design);
        if (!check.IsValid)
        {
            Ui.Toasts.Show($"Cannot save an invalid design as a template: {check.Reason}", ToastKind.Error);
            return;
        }
        var sheet = new DialogSheet(Ui.Dialogs, "Save design as template", "Give this template a short name so you can reuse it later.");
        var box = sheet.Field("Template name", DialogSheet.Input(""));
        box.Loaded += (_, _) => box.Focus();
        sheet.Buttons("Save template", () =>
        {
            if (string.IsNullOrWhiteSpace(box.Text)) { sheet.ShowError("Enter a template name."); return; }
            sheet.Close(true);
        });
        if (await Ui.Dialogs.ShowAsync(sheet) is not true) return;
        var name = box.Text.Trim();
        _customTemplates.RemoveAll(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        _customTemplates.Add(new SavedTemplate(name, Design.ToJson()));
        if (!Templates.Contains(name)) Templates.Add(name);
        try
        {
            File.WriteAllText(CustomTemplatesFile, JsonSerializer.Serialize(_customTemplates));
            Ui.Toasts.Show($"Template \"{name}\" saved.");
        }
        catch (IOException ex)
        {
            Ui.Toasts.Show("Could not save template: " + ex.Message, ToastKind.Error);
        }
    }

    private void LoadCustomTemplates()
    {
        try
        {
            if (!File.Exists(CustomTemplatesFile)) return;
            var list = JsonSerializer.Deserialize<List<SavedTemplate>>(File.ReadAllText(CustomTemplatesFile));
            if (list is null) return;
            _customTemplates.Clear();
            _customTemplates.AddRange(list);
            foreach (var t in _customTemplates)
                if (!Templates.Contains(t.Name)) Templates.Add(t.Name);
        }
        catch (Exception ex) when (ex is IOException or JsonException) { /* ignore corrupt custom list */ }
    }

    [RelayCommand]
    private void ExportDesign()
    {
        SyncDesignFromFields();
        var dialog = new SaveFileDialog { Filter = "VetPOS receipt design|*.json", FileName = "vetpos-receipt-design.json" };
        if (dialog.ShowDialog() != true) return;
        File.WriteAllText(dialog.FileName, Design.ToJson());
        Ui.Toasts.Show("Receipt design exported.");
    }

    [RelayCommand]
    private void ImportDesign()
    {
        var dialog = new OpenFileDialog { Filter = "VetPOS receipt design|*.json" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            var json = File.ReadAllText(dialog.FileName);
            var parsed = ReceiptDesign.FromJsonExact(json);
            Snapshot();
            LoadExact(parsed.ToJson());
            Commit();
            var check = ReceiptCheck.Validate(parsed);
            Ui.Toasts.Show(check.IsValid ? "Receipt design imported." : $"Imported with warning: {check.Reason}", check.IsValid ? ToastKind.Info : ToastKind.Warning);
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            Ui.Toasts.Show("That file is not a valid receipt design.", ToastKind.Error);
        }
    }

    [RelayCommand]
    private async Task ShowVersions()
    {
        var versions = await _historyService.ListAsync();
        if (versions.Count == 0)
        {
            Ui.Toasts.Show("No saved versions yet. Versions are saved automatically when you save or apply changes.", ToastKind.Info);
            return;
        }
        var choice = await Ui.Dialogs.ChooseAsync("Saved receipt versions", "Pick an earlier version to restore into the editor.",
            versions.Select(v => (v.Summary, v.CreatedAtLocal.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture))).ToList(),
            "Restore version");
        if (choice is null) return;
        Snapshot();
        LoadExact(versions[choice.Value].DesignJson);
        Commit();
        Ui.Toasts.Show("Version restored into the editor. Press Save to keep it.");
    }

    [RelayCommand]
    private void SavePaper()
    {
        SyncDesignFromFields();
        LoadExact(ReceiptCheck.SavePaper(Design).ToJson());
        Commit();
        Ui.Toasts.Show("Empty spaces and double lines removed; items on one line.", ToastKind.Info);
    }

    [RelayCommand]
    private void Fix(IssueView? issue)
    {
        if (issue?.Issue.Fix is not { } fix) return;
        SyncDesignFromFields();
        LoadExact(fix(Design).ToJson());
        Commit();
    }

    [RelayCommand]
    private async Task ChooseLogo()
    {
        var dialog = new OpenFileDialog { Filter = "Pictures|*.png;*.jpg;*.jpeg;*.bmp", Title = "Choose the shop logo" };
        if (dialog.ShowDialog() != true) return;
        await Ui.Run(() =>
        {
            _logo.SetLogo(dialog.FileName);
            LogoImage = _logo.Load();
            if (!Pieces.Any(p => p.Type == PieceType.Logo)) Pieces.Insert(0, new ReceiptPiece { Type = PieceType.Logo });
            foreach (var p in Pieces.Where(p => p.Type == PieceType.Logo)) p.Hidden = false;
            Commit();
            Ui.Toasts.Show(LogoImage is null ? "The logo was saved but could not be shown." : "Logo saved. It prints in black and white on the receipt.");
            return Task.CompletedTask;
        });
    }

    [RelayCommand]
    private Task RemoveLogo() => Ui.Run(() =>
    {
        _logo.RemoveLogo();
        LogoImage = null;
        Render();
        return Task.CompletedTask;
    });

    [RelayCommand]
    private async Task Save()
    {
        SyncDesignFromFields();
        var check = ReceiptCheck.Validate(Design);
        if (!check.IsValid)
        {
            ValidationError = check.Reason;
            Ui.Toasts.Show($"Cannot save this bill design: {check.Reason}", ToastKind.Error);
            return;
        }
        await Ui.Run(async () =>
        {
            if (string.IsNullOrWhiteSpace(ShopName)) throw new PosException("Enter the shop name.");
            var previousRaw = await _settings.GetRawAsync(ReceiptDesign.SettingsKey);
            if (!string.IsNullOrWhiteSpace(previousRaw))
                await SaveSnapshotSafeAsync("Before save", previousRaw);

            var shop = await _settings.GetAsync<ShopSettings>(ShopSettings.Key);
            await _settings.SaveAsync(ShopSettings.Key, shop with { Name = ShopName.Trim(), Address = ShopAddress.Trim(), Phone = ShopPhone.Trim(), Email = ShopEmail.Trim() }, Ui.Session.Actor);

            var printer = await _settings.GetAsync<PrinterSettings>(PrinterSettings.Key);
            await _settings.SaveAsync(PrinterSettings.Key, printer with
            {
                CharsPerLine = Narrow ? 32 : 48,
                AutoCut = AutoCut,
                OpenDrawerOnCash = OpenDrawer,
                Copies = Math.Clamp(Copies, 1, 3),
            }, Ui.Session.Actor);

            var savedJson = Design.ToJson();
            await _settings.SaveRawAsync(ReceiptDesign.SettingsKey, savedJson, Ui.Session.Actor);
            await SaveSnapshotSafeAsync("Saved design", savedJson);
            DeleteDraftFile();
            HasPendingDraft = false;
            _savedJson = CurrentJson();
            IsDirty = false;
            Ui.Toasts.Show("Receipt design saved. New bills print like this.");
        });
    }

    private async Task SaveSnapshotSafeAsync(string summary, string? json = null)
    {
        try
        {
            SyncDesignFromFields();
            await _historyService.SaveSnapshotAsync(json ?? Design.ToJson(), summary, Ui.Session.Actor);
        }
        catch (Exception ex)
        {
            Microsoft.Extensions.Logging.LoggerExtensions.LogWarning(Ui.Logger, ex, "Could not snapshot receipt design version");
        }
    }

    [RelayCommand]
    private async Task TestPrint()
    {
        SyncDesignFromFields();
        var check = ReceiptCheck.Validate(Design);
        if (!check.IsValid)
        {
            Ui.Toasts.Show($"Fix the bill design before test printing: {check.Reason}", ToastKind.Error);
            return;
        }
        await Ui.Run(async () =>
        {
            var p = await _settings.GetAsync<PrinterSettings>(PrinterSettings.Key);
            if (p.Mode == PrinterMode.None) { Ui.Toasts.Show("Set up the printer first (Settings → Printer).", ToastKind.Info); return; }
            await Save();
            await _printer.TestAsync(p with { CharsPerLine = Narrow ? 32 : 48, AutoCut = AutoCut, Copies = Math.Clamp(Copies, 1, 3) });
            Ui.Toasts.Show("Test receipt sent to the printer.");
        });
    }
}
