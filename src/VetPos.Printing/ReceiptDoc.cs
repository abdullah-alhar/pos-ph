namespace VetPos.Printing;

/// <summary>A receipt laid out into printer operations (shared by the ESC/POS encoder and the preview).</summary>
public abstract record ReceiptOp;

public sealed record TextOp(string Text, PieceAlign Align, bool Bold, TextSize Size, bool Underline, bool Invert, string PieceId, double LineSpacing = 1.0) : ReceiptOp;

public sealed record LogoOp(PieceAlign Align, string PieceId, LogoSize LogoSize = LogoSize.Medium, bool BlackAndWhite = true) : ReceiptOp;

/// <summary>Two-column row with logo on one side and shop text beside it on the other.</summary>
public sealed record LogoRowOp(PieceAlign LogoSide, LogoSize LogoSize, bool BlackAndWhite, string Text, TextSize TextSize, bool Bold, string PieceId, bool HasLogo = true) : ReceiptOp;

public sealed record BarcodeOp(string Value, string PieceId, PieceAlign Align = PieceAlign.Center, QrSize Size = QrSize.Medium) : ReceiptOp;

public sealed record QrOp(string Value, QrSize Size, string PieceId, PieceAlign Align = PieceAlign.Center) : ReceiptOp;

public sealed record FeedOp(int Lines) : ReceiptOp;

public sealed record CutOp : ReceiptOp;

public sealed record ReceiptDoc(IReadOnlyList<ReceiptOp> Ops, int CharsPerLine)
{
    /// <summary>Roughly how long the paper is, in mm (80 mm printer, ~4 mm per normal line).</summary>
    public int EstimatedLengthMm => (int)Ops.Sum(o => o switch
    {
        TextOp t => (t.Size is TextSize.Tall or TextSize.Large ? 8 : 4) * Math.Max(1.0, t.LineSpacing),
        LogoOp l => l.LogoSize switch { LogoSize.Small => 14, LogoSize.Large => 28, _ => 22 },
        LogoRowOp r => r.LogoSize switch { LogoSize.Small => 16, LogoSize.Large => 28, _ => 22 },
        BarcodeOp b => b.Size switch { QrSize.Small => 12, QrSize.Large => 22, _ => 16 },
        QrOp q => q.Size switch { QrSize.Small => 20, QrSize.Medium => 28, _ => 36 },
        FeedOp f => 4 * f.Lines,
        _ => 0,
    });
}
