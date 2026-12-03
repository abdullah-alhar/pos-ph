using System.Globalization;
using System.Text.Json.Nodes;
using VetPos.Core.Pricing;
using VetPos.Core.Rules;
using VetPos.Data.Services;

namespace VetPos.AI;

/// <summary>
/// A change the AI prepared. It is shown to the person as a card ("Create 3 products …") and is
/// only saved when they press Confirm. Saving goes through the same services as the screens, so the
/// same checks, permissions and activity log apply.
/// </summary>
public abstract class AiAction(string title, IReadOnlyList<string> lines)
{
    public string Title { get; } = title;
    public IReadOnlyList<string> Lines { get; } = lines;
}

public sealed class CreateCategoryAction(string name) : AiAction("Create product category", [name])
{
    public string Name { get; } = name;
}

public sealed class CreateProductsAction(IReadOnlyList<ProductProposal> products)
    : AiAction(
        $"Create {products.Count} product{(products.Count == 1 ? "" : "s")}",
        products.Select(p => $"{p.Name} · {p.Category} · sell {Money.Format(p.SellingPrice, true)}" + (p.CostPrice > 0 ? $" · cost {Money.Format(p.CostPrice, true)}" : "")
            + (p.Problem is null ? "" : $"  (skipped: {p.Problem})")).ToList())
{
    public IReadOnlyList<ProductProposal> Products { get; } = products;
}

public sealed class UpdateProductAction(int productId, string productName, ProductChange change, IReadOnlyList<string> lines)
    : AiAction($"Change {productName}", lines)
{
    public int ProductId { get; } = productId;
    public ProductChange Change { get; } = change;
}

public sealed class RemoveProductAction(int productId, string productName)
    : AiAction($"Remove {productName}", ["Deleted if it was never sold or stocked; otherwise taken off sale (old bills keep it)."])
{
    public int ProductId { get; } = productId;
}

public sealed record ProductChange(string? NewName, string? Category, decimal? SellingPrice, decimal? CostPrice, int? ReorderLevel, bool? Active);

/// <summary>Cost / selling price null = the product's price at the moment it is saved.</summary>
public sealed record StockLine(int ProductId, string Name, int Qty, decimal? CostPrice, decimal? SellingPrice);

public sealed class AddStockAction(IReadOnlyList<StockLine> items, string? invoiceNo)
    : AiAction(
        $"Add stock: {items.Sum(i => i.Qty)} unit{(items.Sum(i => i.Qty) == 1 ? "" : "s")} of {items.Count} product{(items.Count == 1 ? "" : "s")}",
        (invoiceNo is null ? Enumerable.Empty<string>() : [$"Invoice: {invoiceNo}"]).Concat(items.Select(i => $"{i.Name} · +{i.Qty}" + (i.CostPrice is { } c ? $" · cost {Money.Format(c, true)}" : "") + (i.SellingPrice is { } sp ? $" · selling price for all stock {Money.Format(sp, true)}" : ""))).ToList())
{
    public IReadOnlyList<StockLine> Items { get; } = items;
    public string? InvoiceNo { get; } = invoiceNo;
}

public sealed class AdjustStockAction(int batchId, string productName, string batchLabel, int currentQty, int change, string reason)
    : AiAction(
        $"Adjust stock: {productName}",
        [$"Batch: {batchLabel} · on hand {currentQty} → {currentQty + change} ({change:+#;-#})", $"Reason: {reason}"])
{
    public int BatchId { get; } = batchId;
    public string ProductName { get; } = productName;
    public int Change { get; } = change;
    public string Reason { get; } = reason;
}

/// <summary>Builds the AI's proposed changes from its tool arguments, and saves them after the person confirms.</summary>
public sealed class AssistantActions(CatalogService catalog, StockEntryService stock, ProductAssistant products, ShopClock clock)
{
    // ───────── Building (from the AI's tool call) ─────────

    public static CreateCategoryAction BuildCategory(JsonObject args)
    {
        var name = Str(args, "name");
        if (name is null || name.Length > 60) throw new PosException("give a category name between 1 and 60 characters");
        return new CreateCategoryAction(name);
    }

    public static CreateProductsAction BuildCreate(JsonObject args)
    {
        var list = (args["products"] as JsonArray ?? []).OfType<JsonObject>().Take(100).Select(ProductAssistant.Read).ToList();
        if (list.Count == 0) throw new PosException("no products were given");
        return new CreateProductsAction(list);
    }

    public async Task<UpdateProductAction> BuildUpdateAsync(JsonObject args, CancellationToken ct)
    {
        var (id, name) = await FindProductAsync(Str(args, "product"), ct);
        var p = await catalog.GetAsync(id, ct) ?? throw new PosException($"the product \"{name}\" no longer exists");
        var change = new ProductChange(Str(args, "new_name"), Str(args, "category"), Dec(args, "selling_price"), Dec(args, "cost_price"), Int(args, "reorder_level"),
            args["active"] is JsonValue a && a.TryGetValue<bool>(out var on) ? on : null);
        var lines = new List<string>();
        if (change.NewName is { } n && n != p.Name) lines.Add($"Name: {p.Name} → {n}");
        if (change.SellingPrice is { } sp && sp != p.SellingPrice) lines.Add($"Selling price: {Money.Format(p.SellingPrice, true)} → {Money.Format(sp, true)}");
        if (change.CostPrice is { } cp && cp != p.CostPrice) lines.Add($"Cost price: {Money.Format(p.CostPrice, true)} → {Money.Format(cp, true)}");
        if (change.ReorderLevel is { } r && r != p.ReorderLevel) lines.Add($"Reorder level: {p.ReorderLevel} → {r}");
        if (change.Category is { } c) lines.Add($"Category: {c}");
        if (change.Active is { } act && act != p.IsActive) lines.Add(act ? "Switch on (sell again)" : "Switch off (hide from billing)");
        if (lines.Count == 0) throw new PosException($"nothing would change for \"{p.Name}\"; say what to change");
        if (change.SellingPrice is <= 0) throw new PosException("a selling price must be more than 0");
        return new UpdateProductAction(id, p.Name, change, lines);
    }

    public async Task<RemoveProductAction> BuildRemoveAsync(JsonObject args, CancellationToken ct)
    {
        var (id, name) = await FindProductAsync(Str(args, "product"), ct);
        return new RemoveProductAction(id, name);
    }

    public async Task<AddStockAction> BuildAddStockAsync(JsonObject args, CancellationToken ct)
    {
        var items = new List<StockLine>();
        foreach (var o in (args["items"] as JsonArray ?? []).OfType<JsonObject>().Take(100))
        {
            var (id, _) = await FindProductAsync(Str(o, "product"), ct);
            var p = await catalog.GetAsync(id, ct) ?? throw new PosException("a product no longer exists");
            var qty = Int(o, "qty") ?? 0;
            if (qty is <= 0 or > 1_000_000) throw new PosException($"give a quantity of 1 or more for \"{p.Name}\"");
            items.Add(new StockLine(id, p.Name, qty, Dec(o, "cost_price"), Dec(o, "selling_price")));
        }
        if (items.Count == 0) throw new PosException("no items were given");
        return new AddStockAction(items, Str(args, "invoice_no"));
    }

    public async Task<AdjustStockAction> BuildAdjustStockAsync(JsonObject args, CancellationToken ct)
    {
        var (id, _) = await FindProductAsync(Str(args, "product"), ct);
        var detail = await catalog.GetAsync(id, ct) ?? throw new PosException("that product no longer exists");
        var change = Int(args, "change") ?? 0;
        if (change == 0) throw new PosException("give a non-zero quantity change (for example -2 for damaged units)");
        var reason = Str(args, "reason") ?? throw new PosException("give a short reason (for example \"damaged\" or \"stock count\")");
        var wantedBatch = Str(args, "batch_no");
        var batches = detail.Batches.Where(b => b.QtyOnHand > 0 || change > 0).ToList();
        if (batches.Count == 0) batches = detail.Batches.ToList();
        if (batches.Count == 0) throw new PosException($"\"{detail.Name}\" has no stock batches yet; use Add stock first");
        BatchRow? batch;
        if (wantedBatch is not null)
        {
            batch = batches.FirstOrDefault(b => string.Equals(b.BatchNo, wantedBatch, StringComparison.OrdinalIgnoreCase))
                ?? throw new PosException($"no batch \"{wantedBatch}\" found for \"{detail.Name}\"");
        }
        else if (batches.Count == 1)
        {
            batch = batches[0];
        }
        else if (change < 0)
        {
            batch = batches.FirstOrDefault(b => b.QtyOnHand >= -change) ?? batches[0];
        }
        else
        {
            batch = batches[0];
        }
        if (batch.QtyOnHand + change < 0)
            throw new PosException($"only {batch.QtyOnHand} left in batch {batch.BatchNo ?? "(default)"} of \"{detail.Name}\"");
        return new AdjustStockAction(batch.Id, detail.Name, batch.BatchNo ?? "(default)", batch.QtyOnHand, change, reason);
    }

    internal Task<(int Id, string Name)> ResolveProductAsync(string? text, CancellationToken ct) => FindProductAsync(text, ct);

    /// <summary>One product from a name or barcode (tolerates minor typos); asks when truly ambiguous.</summary>
    private async Task<(int Id, string Name)> FindProductAsync(string? text, CancellationToken ct)
    {
        text = (text ?? "").Trim();
        if (text.Length == 0) throw new PosException("say which product");
        var found = await catalog.SearchAsync(text, includeInactive: true, limit: 8, ct: ct);
        var exact = found.Where(p => string.Equals(p.Name, text, StringComparison.OrdinalIgnoreCase) || string.Equals(p.Barcode, text, StringComparison.OrdinalIgnoreCase)).ToList();
        if (exact.Count == 1) return (exact[0].Id, exact[0].Name);
        if (found.Count == 1) return (found[0].Id, found[0].Name);
        if (found.Count > 1)
            throw new PosException($"several products match \"{text}\": {string.Join("; ", found.Select(f => f.Name))}. Ask the person which one");

        // Typo-tolerant fallback (e.g. "vitaming v2" -> "Vitamin V2", "viteam b" -> "Vitamin B")
        var pool = await catalog.SearchAsync(null, includeInactive: true, limit: 400, ct: ct);
        var scored = pool
            .Select(p => (Product: p, Score: Similarity(text, p.Name, p.GenericName)))
            .Where(x => x.Score >= 0.62)
            .OrderByDescending(x => x.Score)
            .Take(5)
            .ToList();
        if (scored.Count == 1 || (scored.Count > 1 && scored[0].Score - scored[1].Score >= 0.12))
            return (scored[0].Product.Id, scored[0].Product.Name);
        if (scored.Count > 1)
            throw new PosException($"several products match \"{text}\": {string.Join("; ", scored.Select(s => s.Product.Name))}. Ask the person which one");
        throw new PosException($"no product matches \"{text}\"");
    }

    private static double Similarity(string query, string name, string? generic)
    {
        static double ScorePair(string q, string target)
        {
            if (string.IsNullOrWhiteSpace(target)) return 0;
            var qTokens = Tokenize(q);
            var tTokens = Tokenize(target);
            if (qTokens.Length == 0 || tTokens.Length == 0) return 0;
            double sum = 0;
            foreach (var qt in qTokens)
            {
                double best = 0;
                foreach (var tt in tTokens)
                {
                    if (tt.Equals(qt, StringComparison.Ordinal)) { best = 1.0; break; }
                    if (tt.StartsWith(qt, StringComparison.Ordinal) || qt.StartsWith(tt, StringComparison.Ordinal))
                    {
                        best = Math.Max(best, 0.9);
                        continue;
                    }
                    var dist = EditDistance(qt, tt);
                    var sim = 1.0 - (double)dist / Math.Max(qt.Length, tt.Length);
                    if (sim > best) best = sim;
                }
                sum += best;
            }
            return sum / qTokens.Length;
        }

        return Math.Max(ScorePair(query, name), ScorePair(query, generic ?? ""));
    }

    private static string[] Tokenize(string s) =>
        s.ToLowerInvariant().Split([' ', '-', '_', '/', '.', ','], StringSplitOptions.RemoveEmptyEntries);

    private static int EditDistance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (var i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= b.Length; j++) d[0, j] = j;
        for (var i = 1; i <= a.Length; i++)
        for (var j = 1; j <= b.Length; j++)
        {
            var cost = a[i - 1] == b[j - 1] ? 0 : 1;
            d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
        }
        return d[a.Length, b.Length];
    }

    // ───────── Saving (after Confirm) ─────────

    /// <summary>Saves a confirmed change and returns what was done, in words for the person.</summary>
    public async Task<string> ExecuteAsync(AiAction action, Actor actor, CancellationToken ct = default)
    {
        actor.RequireOwner("change products or stock with the AI");
        switch (action)
        {
            case CreateCategoryAction c:
                await catalog.SaveCategoryAsync(null, c.Name, actor, ct);
                return $"Category {c.Name} created.";
            case CreateProductsAction c:
            {
                var added = await products.CreateAsync(c.Products, actor, ct);
                var skipped = c.Products.Count - added;
                return $"Added {added} product{(added == 1 ? "" : "s")}." + (skipped > 0 ? $" {skipped} skipped (missing name or price)." : "");
            }
            case UpdateProductAction u:
            {
                var p = await catalog.GetAsync(u.ProductId, ct) ?? throw new PosException("That product no longer exists.");
                var categoryId = p.CategoryId;
                if (u.Change.Category is { Length: > 0 } cat)
                {
                    var existing = (await catalog.CategoriesAsync(ct)).FirstOrDefault(x => string.Equals(x.Name, cat, StringComparison.OrdinalIgnoreCase));
                    categoryId = existing?.Id ?? await catalog.SaveCategoryAsync(null, cat, actor, ct);
                }
                await catalog.SaveAsync(new ProductInput(p.Id, u.Change.NewName ?? p.Name, p.Barcode, p.ExtraBarcodes, categoryId, p.Unit,
                    u.Change.CostPrice ?? p.CostPrice, u.Change.SellingPrice ?? p.SellingPrice, u.Change.ReorderLevel ?? p.ReorderLevel,
                    p.TracksExpiry, u.Change.Active ?? p.IsActive, p.Medicine), actor, ct);
                return $"{u.Change.NewName ?? p.Name} saved.";
            }
            case AddStockAction s:
            {
                var lines = new List<ReceiptLineInput>();
                foreach (var i in s.Items)
                {
                    var p = await catalog.GetAsync(i.ProductId, ct) ?? throw new PosException($"{i.Name} no longer exists.");
                    lines.Add(new ReceiptLineInput(i.ProductId, i.Qty, i.CostPrice ?? p.CostPrice, i.SellingPrice ?? p.SellingPrice, null, null));
                }
                // A new selling price: all stock sells at the new price (the person saw it on the card).
                var questions = await stock.PriceQuestionsAsync(lines, ct);
                var decisions = questions.ToDictionary(q => q.ProductId, _ => PriceDecision.ChangeAll);
                var receipt = await stock.SaveAsync(new ReceiptInput(null, s.InvoiceNo, clock.Today, "Added with the AI assistant", lines), decisions, actor, ct);
                return $"Stock added (delivery {receipt.Number}): {s.Items.Sum(i => i.Qty)} units.";
            }
            case RemoveProductAction r:
            {
                var deleted = await catalog.RemoveAsync(r.ProductId, actor, ct);
                return deleted ? "Product deleted." : "Product taken off sale (it has bills or stock history). Find it under Products → Switched off.";
            }
            case AdjustStockAction a:
            {
                await stock.AdjustBatchAsync(a.BatchId, a.Change, a.Reason, actor, ct);
                return $"Adjusted {a.ProductName} ({a.Change:+#;-#}): {a.Reason}.";
            }
            default:
                throw new PosException("Unknown change.");
        }
    }

    private static string? Str(JsonObject o, string k) => o[k] is JsonValue v && v.TryGetValue<string>(out var s) && !string.IsNullOrWhiteSpace(s) ? s.Trim() : null;

    private static decimal? Dec(JsonObject o, string k) =>
        o[k] is JsonValue v && (v.TryGetValue<decimal>(out var d) || decimal.TryParse(v.ToString().Replace(",", "", StringComparison.Ordinal), NumberStyles.Number, CultureInfo.InvariantCulture, out d))
            ? Money.Round(d) : null;

    private static int? Int(JsonObject o, string k) =>
        o[k] is JsonValue v && (v.TryGetValue<int>(out var i) || (v.TryGetValue<decimal>(out var d) && d is >= int.MinValue and <= int.MaxValue && d == Math.Floor(d) && (i = (int)d) == d)) ? i : null;
}
