using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using VetPos.Core.Domain;
using VetPos.Core.Pricing;

namespace VetPos.Printing;

/// <summary>Turns a design + a bill into printer lines. Pure: the same input always prints the same.</summary>
public static partial class ReceiptRenderer
{
    public static ReceiptDoc Render(ReceiptDesign design, ReceiptData data, int charsPerLine = 48, bool hasLogo = false, int feedLines = 4, bool cut = true)
    {
        var w = Math.Clamp(charsPerLine, 24, 64);
        var ops = new List<ReceiptOp>();
        if (design.MarginTop > 0) ops.Add(new FeedOp(Math.Clamp(design.MarginTop, 1, 5)));

        foreach (var p in design.Pieces)
        {
            if (p.Hidden || !Holds(p.When, data)) continue;
            switch (p.Type)
            {
                case PieceType.Logo:
                    RenderLogo(ops, p, design, data, w, hasLogo);
                    break;
                case PieceType.Text:
                    var text = Fill(p.Text, design, data);
                    if (p.Uppercase) text = text.ToUpperInvariant();
                    if (string.IsNullOrWhiteSpace(text) || HasEmptyField(p.Text, design, data)) break;
                    var width = p.Size is TextSize.Wide or TextSize.Large ? w / 2 : w;
                    foreach (var line in text.Split('\n').SelectMany(l => Wrap(l, width)))
                        ops.Add(new TextOp(line, p.Align, p.Bold, p.Size, p.Underline, p.Invert, p.Id, p.LineSpacing));
                    break;
                case PieceType.Pair:
                    var leftHasLogo = p.Text.Contains("{logo}", StringComparison.OrdinalIgnoreCase);
                    var rightHasLogo = p.Right.Contains("{logo}", StringComparison.OrdinalIgnoreCase);
                    if (leftHasLogo || rightHasLogo)
                    {
                        var sideText = Fill(leftHasLogo ? p.Right : p.Text, design, data);
                        if (p.Uppercase) sideText = sideText.ToUpperInvariant();
                        ops.Add(new LogoRowOp(leftHasLogo ? PieceAlign.Left : PieceAlign.Right, p.LogoSize, p.LogoBw, sideText, p.Size, p.Bold, p.Id, hasLogo));
                    }
                    else
                    {
                        var lText = Fill(p.Text, design, data);
                        var rText = Fill(p.Right, design, data);
                        if (p.Uppercase) { lText = lText.ToUpperInvariant(); rText = rText.ToUpperInvariant(); }
                        ops.Add(new TextOp(Columns(lText, rText, w, p.LeftPercent), PieceAlign.Left, p.Bold, p.Size == TextSize.Normal ? TextSize.Normal : p.Size, p.Underline, p.Invert, p.Id, p.LineSpacing));
                    }
                    break;
                case PieceType.Divider:
                    var ch = p.DividerChar is '\0' or ' ' ? '-' : p.DividerChar;
                    var pattern = p.Style switch
                    {
                        DividerStyle.Solid => "_",
                        DividerStyle.DoubleLine => "=",
                        DividerStyle.Dotted => ". ",
                        DividerStyle.Stars => "* ",
                        _ => ch.ToString(),
                    };
                    var count = Math.Clamp(p.DividerThickness, 1, 2);
                    var lineWidth = Math.Clamp((w * Math.Clamp(p.DividerWidthPercent, 10, 100) + 50) / 100, 1, w);
                    // Keep full-width lines on the existing printer path.
                    var lineAlign = lineWidth == w ? PieceAlign.Left : p.Align;
                    var divider = Repeat(pattern, lineWidth);
                    for (var k = 0; k < count; k++) ops.Add(Plain(divider, p.Id, lineAlign));
                    break;
                case PieceType.Space:
                    var lines = p.Lines > 0 ? p.Lines : Math.Clamp((int)Math.Ceiling(p.SpaceMm / 4.0), 1, 5);
                    ops.Add(new FeedOp(Math.Clamp(lines, 1, 5)));
                    break;
                case PieceType.Items:
                    Items(ops, p, data, w);
                    break;
                case PieceType.Totals:
                    Totals(ops, p, data, w);
                    break;
                case PieceType.Payments:
                    foreach (var pay in data.Payments)
                    {
                        if (pay.Method == PaymentMethod.Cash && !p.ShowCash) continue;
                        if (pay.Method == PaymentMethod.Card && !p.ShowCard) continue;
                        var label = pay.Method switch { PaymentMethod.Cash => "Cash", PaymentMethod.Card => "Card", _ => "Bank transfer" };
                        if (pay.Reference is { Length: > 0 } r) label += " " + r;
                        ops.Add(Plain(Columns(label, MoneyText.M(pay.Method == PaymentMethod.Cash ? pay.Tendered : pay.Amount), w), p.Id));
                    }
                    if (p.ShowChange && data.Change > 0)
                        ops.Add(new TextOp(Columns("Change", MoneyText.M(data.Change), w), PieceAlign.Left, true, TextSize.Normal, false, false, p.Id));
                    if (p.ShowBalance)
                    {
                        var paid = data.Payments.Sum(x => x.Amount);
                        var balance = Math.Max(0, data.Total - paid);
                        if (balance > 0)
                            ops.Add(new TextOp(Columns("Balance due", MoneyText.M(balance), w), PieceAlign.Left, true, TextSize.Normal, false, false, p.Id));
                    }
                    break;
                case PieceType.ItemCount:
                    ops.Add(Plain($"Items: {data.Lines.Count}   Units: {data.Units}", p.Id, PieceAlign.Left));
                    break;
                case PieceType.Savings:
                    if (data.Saved > 0) ops.Add(new TextOp($"You saved Rs {MoneyText.M(data.Saved)} today!", PieceAlign.Center, true, TextSize.Normal, false, false, p.Id));
                    break;
                case PieceType.Barcode:
                    var codeVal = Fill(string.IsNullOrWhiteSpace(p.BarcodeValue) ? "{bill_no}" : p.BarcodeValue, design, data);
                    ops.Add(new BarcodeOp(codeVal, p.Id, p.BarcodeAlign, p.BarcodeSize));
                    break;
                case PieceType.Qr:
                    if (!string.IsNullOrWhiteSpace(p.Value)) ops.Add(new QrOp(p.Value.Trim(), p.QrSize, p.Id, p.QrAlign));
                    break;
                case PieceType.Signature:
                    ops.Add(new FeedOp(2));
                    ops.Add(Plain(new string('.', Math.Min(w, 32)), p.Id));
                    ops.Add(Plain(Fill(string.IsNullOrWhiteSpace(p.Text) ? "Signature" : p.Text, design, data), p.Id));
                    break;
            }
        }
        if (data.IsVoided) ops.Insert(0, new TextOp("*** VOIDED ***", PieceAlign.Center, true, TextSize.Large, false, false, "void"));
        else if (data.IsReprint && design.ShowCopyMark && !design.Pieces.Any(x => !x.Hidden && x.When == PrintWhen.Reprint))
            ops.Insert(0, new TextOp("COPY", PieceAlign.Center, true, TextSize.Normal, false, false, "copy"));
        var totalFeed = feedLines + Math.Max(0, design.MarginBottom);
        if (totalFeed > 0) ops.Add(new FeedOp(totalFeed));
        if (cut) ops.Add(new CutOp());
        return new ReceiptDoc(ops, w);
    }

    private static void RenderLogo(List<ReceiptOp> ops, ReceiptPiece p, ReceiptDesign design, ReceiptData data, int w, bool hasLogo)
    {
        var sideText = Fill(string.IsNullOrWhiteSpace(p.Text) ? "{shop_name}" : p.Text, design, data);
        if (p.Uppercase) sideText = sideText.ToUpperInvariant();
        switch (p.LogoLayout)
        {
            case LogoLayout.LogoLeftTextRight:
                ops.Add(new LogoRowOp(PieceAlign.Left, p.LogoSize, p.LogoBw, sideText, p.Size, p.Bold, p.Id, hasLogo));
                break;
            case LogoLayout.LogoRightTextLeft:
                ops.Add(new LogoRowOp(PieceAlign.Right, p.LogoSize, p.LogoBw, sideText, p.Size, p.Bold, p.Id, hasLogo));
                break;
            case LogoLayout.LogoAboveText:
                if (hasLogo) ops.Add(new LogoOp(p.Align, p.Id, p.LogoSize, p.LogoBw));
                var width = p.Size is TextSize.Wide or TextSize.Large ? w / 2 : w;
                foreach (var line in sideText.Split('\n').SelectMany(l => Wrap(l, width)))
                    ops.Add(new TextOp(line, p.Align, p.Bold, p.Size, p.Underline, p.Invert, p.Id, p.LineSpacing));
                break;
            default:
                if (hasLogo) ops.Add(new LogoOp(p.Align, p.Id, p.LogoSize, p.LogoBw));
                break;
        }
    }

    private static TextOp Plain(string text, string id, PieceAlign align = PieceAlign.Left) => new(text, align, false, TextSize.Normal, false, false, id);

    private static void Items(List<ReceiptOp> ops, ReceiptPiece p, ReceiptData data, int w)
    {
        var n = 0;
        var numbered = p.Numbered || p.ShowItemNo;
        var size = p.ItemsFontSize;
        var itemW = size is TextSize.Wide or TextSize.Large ? w / 2 : w;
        foreach (var l in data.Lines)
        {
            n++;
            var prefix = numbered ? $"{n}. " : "";
            var name = p.ShowItemName ? l.Name : "";
            var qtyPart = p.ShowItemQty ? $"{l.Qty}" : "";
            var pricePart = p.ShowItemUnitPrice ? MoneyText.M(l.UnitPrice) : "";
            var totalPart = p.ShowItemTotal ? MoneyText.M(l.UnitPrice * l.Qty) : "";
            var qtyPrice = (p.ShowItemQty, p.ShowItemUnitPrice) switch
            {
                (true, true) => $"{qtyPart} x {pricePart}",
                (true, false) => $"x{qtyPart}",
                (false, true) => pricePart,
                _ => "",
            };

            if (p.Layout == ItemLayout.OneLine)
            {
                var right = string.IsNullOrEmpty(qtyPrice) ? totalPart : string.IsNullOrEmpty(totalPart) ? qtyPrice : $"{qtyPrice} {totalPart,10}";
                var nameWidth = itemW - right.Length - 1;
                if (nameWidth >= 12)
                {
                    ops.Add(new TextOp(Fit(Printable(prefix + name), nameWidth).PadRight(nameWidth) + " " + right, PieceAlign.Left, false, size, false, false, p.Id));
                }
                else
                {
                    if (!string.IsNullOrEmpty(name)) ops.Add(new TextOp(Fit(Printable(prefix + name), itemW), PieceAlign.Left, false, size, false, false, p.Id));
                    if (!string.IsNullOrEmpty(right)) ops.Add(new TextOp(right.Trim().PadLeft(itemW), PieceAlign.Left, false, size, false, false, p.Id));
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(name))
                    foreach (var line in Wrap(prefix + name, itemW)) ops.Add(new TextOp(line, PieceAlign.Left, true, size, false, false, p.Id));
                var detailLine = Columns(string.IsNullOrEmpty(qtyPrice) ? "" : "  " + qtyPrice, totalPart, itemW);
                if (!string.IsNullOrWhiteSpace(detailLine)) ops.Add(new TextOp(detailLine, PieceAlign.Left, false, size, false, false, p.Id));
            }
            if (p.ShowBarcode && l.Barcode is { Length: > 0 }) ops.Add(Plain("  " + l.Barcode, p.Id));
            if (p.ShowBatchExpiry && (l.BatchNo is { Length: > 0 } || l.ExpiryDate is not null))
            {
                var exp = l.ExpiryDate is { } ed ? $"Exp {ed:dd/MM/yyyy}" : "";
                var bat = l.BatchNo is { Length: > 0 } b ? $"Batch {b}" : "";
                var joined = string.Join("  ", new[] { bat, exp }.Where(x => x.Length > 0));
                if (joined.Length > 0) ops.Add(Plain("  " + joined, p.Id));
            }
            if (p.ShowDiscounts && l.DiscountAmount > 0)
                ops.Add(Plain(Columns($"  Discount{(l.DiscountText is { } dt ? $" ({dt})" : "")}", "-" + MoneyText.M(l.DiscountAmount), w), p.Id));
            if (p.ShowPriceChanges && l.PriceChanged)
                ops.Add(Plain($"  (was {MoneyText.M(l.ListPrice)})", p.Id));
        }
    }

    private static void Totals(List<ReceiptOp> ops, ReceiptPiece p, ReceiptData data, int w)
    {
        if (p.ShowSubtotal) ops.Add(Plain(Columns("Subtotal", MoneyText.M(data.Subtotal), w), p.Id));
        if (p.ShowTotalDiscounts && data.LineDiscountTotal > 0)
            ops.Add(Plain(Columns("Item discounts", "-" + MoneyText.M(data.LineDiscountTotal), w), p.Id));
        if (p.ShowTotalDiscounts && data.BillDiscountAmount > 0)
            ops.Add(Plain(Columns($"Bill discount{(data.BillDiscountText is { } t ? $" ({t})" : "")}", "-" + MoneyText.M(data.BillDiscountAmount), w), p.Id));
        if (p.ShowTax && p.TaxPercent > 0)
        {
            var tax = Money.Round(data.Total * p.TaxPercent / (100m + p.TaxPercent));
            ops.Add(Plain(Columns($"Tax ({p.TaxPercent:0.##}%)", MoneyText.M(tax), w), p.Id));
        }
        var total = p.ShowRounding ? Math.Round(data.Total, 0, MidpointRounding.AwayFromZero) : data.Total;
        if (p.ShowRounding && total != data.Total)
            ops.Add(Plain(Columns("Rounding", MoneyText.M(total - data.Total), w), p.Id));

        var amount = "Rs " + MoneyText.M(total);
        if (p.BigTotal && "TOTAL".Length + 1 + amount.Length <= w / 2)
            ops.Add(new TextOp(Columns("TOTAL", amount, w / 2), PieceAlign.Left, true, TextSize.Large, false, false, p.Id));
        else if (p.BigTotal)
        {
            ops.Add(new TextOp("TOTAL", PieceAlign.Left, true, TextSize.Normal, false, false, p.Id));
            ops.Add(new TextOp(amount, PieceAlign.Right, true, amount.Length <= w / 2 ? TextSize.Large : TextSize.Tall, false, false, p.Id));
        }
        else
            ops.Add(new TextOp(Columns("TOTAL", amount, w), PieceAlign.Left, true, TextSize.Normal, false, false, p.Id));
    }

    public static bool Holds(PrintWhen when, ReceiptData d) => when switch
    {
        PrintWhen.Cash => d.Payments.Any(p => p.Method == PaymentMethod.Cash),
        PrintWhen.Card => d.Payments.Any(p => p.Method == PaymentMethod.Card),
        PrintWhen.Bank => d.Payments.Any(p => p.Method == PaymentMethod.BankTransfer),
        PrintWhen.Discount => d.LineDiscountTotal + d.BillDiscountAmount > 0,
        PrintWhen.PriceChanged => d.Lines.Any(l => l.PriceChanged),
        PrintWhen.Reprint => d.IsReprint,
        PrintWhen.NotReprint => !d.IsReprint,
        _ => true,
    };

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex FieldRe();

    public static string Fill(string text, ReceiptDesign design, ReceiptData d) =>
        FieldRe().Replace(text ?? "", m => Value(m.Groups[1].Value, design, d) ?? m.Value);

    /// <summary>A line whose fields are all empty (e.g. "Tel: {shop_phone}" with no phone) is left out.</summary>
    private static bool HasEmptyField(string text, ReceiptDesign design, ReceiptData d)
    {
        var fields = FieldRe().Matches(text ?? "").Select(m => Value(m.Groups[1].Value, design, d)).ToList();
        return fields.Count > 0 && fields.All(string.IsNullOrWhiteSpace);
    }

    private static string? Value(string field, ReceiptDesign design, ReceiptData d) => field switch
    {
        "shop_name" => d.ShopName,
        "shop_address" => d.ShopAddress,
        "shop_phone" => d.ShopPhone,
        "shop_email" => d.ShopEmail,
        "header" => design.HeaderText,
        "footer" => design.FooterText,
        "bill_no" => d.BillNumber.ToString(CultureInfo.InvariantCulture),
        "date" => d.Date.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
        "day" => d.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
        "time" => d.Date.ToString("HH:mm", CultureInfo.InvariantCulture),
        "cashier" => d.Cashier,
        "customer" => "Walk-in",
        "total" => "Rs " + MoneyText.M(d.Total),
        "item_count" => d.Lines.Count.ToString(CultureInfo.InvariantCulture),
        "payment_method" => string.Join(" + ", d.Payments.Select(p => p.Method switch { PaymentMethod.Cash => "Cash", PaymentMethod.Card => "Card", _ => "Bank" }).Distinct()),
        "note" => d.Note ?? "",
        _ => null,
    };

    public static string Columns(string left, string right, int width, int leftPercent = 50)
    {
        left = Printable(left);
        right = Printable(right);
        var maxLeft = leftPercent == 70 ? Math.Max(4, (width * 70 / 100) - 1) : width - right.Length - 1;
        var space = Math.Min(width - right.Length - 1, maxLeft);
        if (space < 4) return Fit(left + " " + right, width);
        return Fit(left, space).PadRight(width - right.Length - 1) + " " + right;
    }

    private static string Fit(string s, int width) => s.Length <= width ? s : s[..Math.Max(0, width - 1)] + ".";

    private static string Repeat(string pattern, int width)
    {
        var sb = new StringBuilder();
        while (sb.Length < width) sb.Append(pattern);
        return sb.ToString()[..width].TrimEnd();
    }

    /// <summary>Splits text into lines no longer than <paramref name="width"/>, breaking on spaces.</summary>
    public static IEnumerable<string> Wrap(string text, int width)
    {
        text = Printable(text).TrimEnd();
        if (text.Length == 0) yield break;
        var line = new StringBuilder();
        foreach (var word in text.Split(' '))
        {
            var w = word;
            while (w.Length > width)
            {
                if (line.Length > 0) { yield return line.ToString(); line.Clear(); }
                yield return w[..width];
                w = w[width..];
            }
            if (line.Length + (line.Length > 0 ? 1 : 0) + w.Length > width) { yield return line.ToString(); line.Clear(); }
            if (line.Length > 0) line.Append(' ');
            line.Append(w);
        }
        if (line.Length > 0) yield return line.ToString();
    }

    private static readonly Dictionary<char, string> Swap = new()
    {
        ['–'] = "-", ['—'] = "-", ['−'] = "-", ['‘'] = "'", ['’'] = "'", ['“'] = "\"", ['”'] = "\"",
        ['•'] = "*", ['×'] = "x", ['…'] = "...", ['→'] = "->", ['\u00A0'] = " ",
    };

    /// <summary>Receipt printers use a simple character set: keep plain ASCII, swap common symbols, and preserve Sinhala/Tamil scripts for preview/UTF-8 printers.</summary>
    public static string Printable(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var ch in text.Normalize(NormalizationForm.FormKD))
        {
            if (Swap.TryGetValue(ch, out var r)) sb.Append(r);
            else if (ch is >= '\u0D80' and <= '\u0DFF' or >= '\u0B80' and <= '\u0BFF') sb.Append(ch);
            else if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            else sb.Append(ch is >= ' ' and <= '~' ? ch : '?');
        }
        return sb.ToString();
    }

    /// <summary>The receipt as plain text (file printing, tests and the "printer view").</summary>
    public static string ToText(ReceiptDoc doc)
    {
        var sb = new StringBuilder();
        var w = doc.CharsPerLine;
        foreach (var op in doc.Ops)
        {
            switch (op)
            {
                case TextOp t:
                    var text = t.Size is TextSize.Wide or TextSize.Large ? string.Join(" ", t.Text.ToCharArray()) : t.Text;
                    sb.AppendLine(t.Align switch
                    {
                        PieceAlign.Center => text.PadLeft((w + text.Length) / 2),
                        PieceAlign.Right => text.PadLeft(w),
                        _ => text,
                    });
                    break;
                case LogoOp l:
                    sb.AppendLine(l.Align switch
                    {
                        PieceAlign.Center => "[LOGO]".PadLeft((w + 6) / 2),
                        PieceAlign.Right => "[LOGO]".PadLeft(w),
                        _ => "[LOGO]",
                    });
                    break;
                case LogoRowOp row:
                    foreach (var line in row.Text.Split('\n'))
                    {
                        var l = row.LogoSide == PieceAlign.Left ? "[LOGO]" : line.Trim();
                        var r = row.LogoSide == PieceAlign.Left ? line.Trim() : "[LOGO]";
                        sb.AppendLine(Columns(l, r, w));
                    }
                    break;
                case BarcodeOp b: sb.AppendLine($"||| {b.Value} |||".PadLeft((w + b.Value.Length + 8) / 2)); break;
                case QrOp q: sb.AppendLine("[QR " + q.Value + "]"); break;
                case FeedOp f: for (var i = 0; i < f.Lines; i++) sb.AppendLine(); break;
                case CutOp: sb.AppendLine(new string('~', w)); break;
            }
        }
        return sb.ToString();
    }
}
