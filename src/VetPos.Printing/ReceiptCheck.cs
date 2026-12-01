namespace VetPos.Printing;

public enum IssueLevel { Error, Warning, Tip }

public sealed record ReceiptIssue(IssueLevel Level, string Message, string? PieceId, Func<ReceiptDesign, ReceiptDesign>? Fix, string? FixLabel);

public sealed record ReceiptValidation(bool IsValid, string? Reason);

/// <summary>A preflight for the receipt design, with one-click fixes where possible.</summary>
public static class ReceiptCheck
{
    /// <summary>
    /// Hard validity gate: a design is valid only if it has at least one layer, no unknown layer types,
    /// and at least one visible Items piece and one visible Totals piece.
    /// </summary>
    public static ReceiptValidation Validate(ReceiptDesign? d)
    {
        if (d is null || d.Pieces.Count == 0)
            return new(false, "The receipt has no layers.");
        if (d.Pieces.Any(p => !Enum.IsDefined(p.Type)))
            return new(false, "The receipt contains an unknown layer type.");
        var visible = d.Pieces.Where(p => !p.Hidden).ToList();
        if (!visible.Any(p => p.Type == PieceType.Items))
            return new(false, "The receipt does not show the items bought.");
        if (!visible.Any(p => p.Type == PieceType.Totals))
            return new(false, "The receipt does not show the total.");
        return new(true, null);
    }

    public static IReadOnlyList<ReceiptIssue> Check(ReceiptDesign d, int charsPerLine = 48)
    {
        var issues = new List<ReceiptIssue>();
        var visible = d.Pieces.Where(p => !p.Hidden).ToList();

        if (!visible.Any(p => p.Type == PieceType.Items))
            issues.Add(new(IssueLevel.Error, "The receipt does not show the items bought.", null, x => Insert(x, PieceType.Items), "Add items"));
        if (!visible.Any(p => p.Type == PieceType.Totals))
            issues.Add(new(IssueLevel.Error, "The receipt does not show the total.", null, x => Insert(x, PieceType.Totals), "Add total"));
        if (!visible.Any(p => p.Type == PieceType.Barcode) && !visible.Any(p => p.Text.Contains("{bill_no}", StringComparison.Ordinal) || p.Right.Contains("{bill_no}", StringComparison.Ordinal)))
            issues.Add(new(IssueLevel.Warning, "The bill number is not printed, so the bill is hard to find later.", null, x => Insert(x, PieceType.Barcode), "Add bill barcode"));
        if (!visible.Any(p => p.Type == PieceType.Payments))
            issues.Add(new(IssueLevel.Tip, "Customers like to see what they paid and their change.", null, x => Insert(x, PieceType.Payments), "Add payment"));

        foreach (var p in visible)
        {
            if (p.Type == PieceType.Qr && string.IsNullOrWhiteSpace(p.Value))
                issues.Add(new(IssueLevel.Error, "A QR code is empty.", p.Id, null, null));
            if (p.Type == PieceType.Text && p.Size is TextSize.Wide or TextSize.Large && !p.Text.Contains('{', StringComparison.Ordinal) && p.Text.Length > charsPerLine / 2)
                issues.Add(new(IssueLevel.Warning, $"\"{ReceiptFields.Describe(p)}\" is too long for big letters and will wrap.", p.Id, x => Set(x, p.Id, q => q.Size = TextSize.Tall), "Use tall letters"));
            if (p.Type == PieceType.Text && string.IsNullOrWhiteSpace(p.Text))
                issues.Add(new(IssueLevel.Tip, "There is an empty text piece.", p.Id, x => Remove(x, p.Id), "Remove it"));
        }
        for (var i = 1; i < visible.Count; i++)
            if (visible[i].Type == PieceType.Divider && visible[i - 1].Type == PieceType.Divider)
                issues.Add(new(IssueLevel.Tip, "Two lines in a row waste paper.", visible[i].Id, x => Remove(x, visible[i].Id), "Remove one"));
        return issues;
    }

    /// <summary>Less paper: removes empty spaces and consecutive dividers, switches items to one line, and NEVER removes Items or Totals.</summary>
    public static ReceiptDesign SavePaper(ReceiptDesign d)
    {
        var copy = d.Clone();
        var result = new List<ReceiptPiece>();
        foreach (var p in copy.Pieces)
        {
            if (!p.Locked && p.Type is not (PieceType.Items or PieceType.Totals))
            {
                if (p.Type == PieceType.Space) continue;
                if (p.Type == PieceType.Divider && result.LastOrDefault(x => !x.Hidden)?.Type == PieceType.Divider) continue;
            }
            if (!p.Locked && p.Type == PieceType.Items) p.Layout = ItemLayout.OneLine;
            result.Add(p);
        }
        copy.Pieces = result;
        return copy;
    }

    private static ReceiptDesign Insert(ReceiptDesign d, PieceType type)
    {
        var copy = d.Clone();
        // If a hidden piece of this type already exists, show it instead of duplicating; otherwise insert in a sensible spot.
        var hidden = copy.Pieces.FirstOrDefault(p => p.Type == type && p.Hidden);
        if (hidden is not null)
        {
            hidden.Hidden = false;
            return copy;
        }
        var at = type == PieceType.Items
            ? copy.Pieces.FindIndex(p => p.Type == PieceType.Totals)
            : type == PieceType.Totals
                ? copy.Pieces.FindIndex(p => p.Type == PieceType.Payments)
                : copy.Pieces.FindIndex(p => p.Type == PieceType.Text && p.Text.Contains("{footer}", StringComparison.Ordinal));
        copy.Pieces.Insert(at < 0 ? copy.Pieces.Count : at, new ReceiptPiece { Type = type });
        return copy;
    }

    private static ReceiptDesign Remove(ReceiptDesign d, string id)
    {
        var copy = d.Clone();
        copy.Pieces = copy.Pieces.Where(p => p.Id != id).ToList();
        return copy;
    }

    private static ReceiptDesign Set(ReceiptDesign d, string id, Action<ReceiptPiece> change)
    {
        var copy = d.Clone();
        var i = copy.Pieces.FindIndex(p => p.Id == id);
        if (i >= 0) change(copy.Pieces[i]);
        return copy;
    }
}
