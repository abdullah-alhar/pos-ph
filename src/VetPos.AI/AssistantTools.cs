using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using VetPos.Core.Pricing;
using VetPos.Core.Rules;
using VetPos.Core.Settings;
using VetPos.Data.Services;

namespace VetPos.AI;

/// <summary>
/// The tools the AI may call. Reading tools run here, on the shop's own data; the AI only sees
/// their results. Change tools (owner only) never change anything themselves: they prepare a card
/// the person checks and confirms (see <see cref="AssistantActions"/>).
/// </summary>
public sealed class AssistantTools(
    ReportService reports,
    CatalogService catalog,
    SaleService sales,
    ShopClock clock,
    AssistantActions actions,
    BillStore? billStore = null,
    StockEntryService? stockEntry = null,
    SettingsService? settings = null)
{
    private static readonly (string Target, string Label, bool OwnerOnly)[] Screens =
    [
        ("home", "Open overview", false), ("billing", "Open billing", false),
        ("products", "Open products", false), ("products:low", "Open low stock", false),
        ("stock", "Open stock entry", false), ("labels", "Open labels", false),
        ("reports:today", "Open today's report", false), ("reports:sales", "Open sales report", false),
        ("reports:stock", "Open stock value report", false), ("reports:expiry", "Open stock and expiry report", false),
        ("reports:bills", "Open bills", false), ("reports:changes", "Open price & discount changes", false),
        ("reports:profit", "Open profit report", true), ("receipt", "Open bill editor", true),
        ("settings:shop", "Open shop settings", true), ("settings:billing", "Open billing settings", true),
        ("settings:printer", "Open printer settings", true), ("settings:backups", "Open backup settings", true),
        ("settings:appearance", "Open appearance settings", true), ("settings:ai", "Open AI settings", true),
    ];

    internal static AiLink? ScreenLink(string? target, Actor actor) =>
        Screens.Where(s => s.Target == target && (!s.OwnerOnly || actor.IsOwner))
            .Select(s => new AiLink(s.Label, s.Target)).FirstOrDefault();

    private static JsonObject Fn(string name, string description, JsonObject properties, params string[] required) => new()
    {
        ["type"] = "function",
        ["function"] = new JsonObject
        {
            ["name"] = name,
            ["description"] = description,
            ["parameters"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = properties,
                ["required"] = new JsonArray(required.Select(r => (JsonNode)r).ToArray()),
            },
        },
    };

    private static JsonObject Date(string what) => new() { ["type"] = "string", ["description"] = $"{what}, format YYYY-MM-DD" };

    public static JsonArray Definitions(Actor actor)
    {
        var list = new JsonArray
        {
            Fn("get_sales_summary", "Shop sales totals, bills and discounts for a date range.",
                new JsonObject { ["from_date"] = Date("Start"), ["to_date"] = Date("End") }, "from_date", "to_date"),
            Fn("get_product_sales", "Sales units and revenue for ONE specific product (defaults to last 30 days if dates omitted).",
                new JsonObject { ["product"] = new JsonObject { ["type"] = "string", ["description"] = "Product name or barcode" }, ["from_date"] = Date("Start (optional)"), ["to_date"] = Date("End (optional)") }, "product"),
            Fn("get_top_products", "Top selling products between two dates.",
                new JsonObject { ["from_date"] = Date("Start"), ["to_date"] = Date("End"), ["limit"] = new JsonObject { ["type"] = "integer", ["description"] = "1..30" } },
                "from_date", "to_date"),
            Fn("get_expiring_stock", "Expired or soon-to-expire batches.",
                new JsonObject { ["days"] = new JsonObject { ["type"] = "integer", ["description"] = "1..90 (default 30)" } }),
            Fn("get_categories", "Product categories and counts.", []),
            Fn("open_screen", "Offer a button opening a VetPOS screen.",
                new JsonObject { ["target"] = new JsonObject { ["type"] = "string",
                    ["enum"] = new JsonArray(Screens.Where(s => !s.OwnerOnly || actor.IsOwner).Select(s => (JsonNode)JsonValue.Create(s.Target)).ToArray()) } }, "target"),
            Fn("get_low_stock", "Low or out-of-stock products.", []),
            Fn("search_product", "Find products by name, generic name or barcode.",
                new JsonObject { ["name_or_barcode"] = new JsonObject { ["type"] = "string" } }, "name_or_barcode"),
            Fn("get_bill", "Look up one bill by number.",
                new JsonObject { ["bill_number"] = new JsonObject { ["type"] = "integer" } }, "bill_number"),
            Fn("list_bills", "List/search bills in a date range (defaults to today).",
                new JsonObject
                {
                    ["from_date"] = Date("Start (optional)"),
                    ["to_date"] = Date("End (optional)"),
                    ["search"] = new JsonObject { ["type"] = "string" },
                    ["limit"] = new JsonObject { ["type"] = "integer" },
                }),
            Fn("get_held_bills", "Currently held/parked bills.", []),
            Fn("get_stock_summary", "Total products, units and stock value.", []),
            Fn("get_suppliers", "Suppliers and recent deliveries.", []),
            Fn("get_change_log", "Price/discount changes (or owner activity log).",
                new JsonObject
                {
                    ["from_date"] = Date("Start (optional)"),
                    ["to_date"] = Date("End (optional)"),
                    ["search"] = new JsonObject { ["type"] = "string" },
                }),
            Fn("get_product_batches", "Batches and expiry dates for one product.",
                new JsonObject { ["product"] = new JsonObject { ["type"] = "string" } }, "product"),
            Fn("get_shop_info", "Shop name, printer width, backup and AI config.", []),
        };
        if (actor.IsOwner)
        {
            list.Add(Fn("propose_create_category", "Prepare a new product category for the owner to confirm.",
                new JsonObject { ["name"] = new JsonObject { ["type"] = "string" } }, "name"));
            list.Add(Fn("propose_create_products",
                "Prepare NEW products for the owner to confirm (nothing is saved until they press Confirm). One product per pack size; put the size in the name.",
                new JsonObject { ["products"] = new JsonObject { ["type"] = "array", ["items"] = ProductAssistant.ProductItemSchema() } }, "products"));
            list.Add(Fn("propose_update_product",
                "Prepare a change to ONE existing product (price, cost, name, category, reorder level, or switch it on/off) for the owner to confirm.",
                new JsonObject
                {
                    ["product"] = new JsonObject { ["type"] = "string", ["description"] = "Current product name or barcode" },
                    ["new_name"] = new JsonObject { ["type"] = "string" },
                    ["selling_price"] = new JsonObject { ["type"] = "number" },
                    ["cost_price"] = new JsonObject { ["type"] = "number" },
                    ["category"] = new JsonObject { ["type"] = "string" },
                    ["reorder_level"] = new JsonObject { ["type"] = "integer" },
                    ["active"] = new JsonObject { ["type"] = "boolean", ["description"] = "false = switch off (hide from billing)" },
                }, "product"));
            list.Add(Fn("propose_remove_product",
                "Prepare removing ONE product for the owner to confirm (unused products are deleted; products with history are taken off sale).",
                new JsonObject { ["product"] = new JsonObject { ["type"] = "string", ["description"] = "Product name or barcode" } }, "product"));
            list.Add(Fn("propose_add_stock",
                "Prepare a stock delivery (stock in) for the owner to confirm: products and quantities received, optionally cost and selling price.",
                new JsonObject
                {
                    ["items"] = new JsonObject
                    {
                        ["type"] = "array",
                        ["items"] = new JsonObject
                        {
                            ["type"] = "object",
                            ["properties"] = new JsonObject
                            {
                                ["product"] = new JsonObject { ["type"] = "string", ["description"] = "Product name or barcode" },
                                ["qty"] = new JsonObject { ["type"] = "integer" },
                                ["cost_price"] = new JsonObject { ["type"] = "number" },
                                ["selling_price"] = new JsonObject { ["type"] = "number" },
                            },
                            ["required"] = new JsonArray("product", "qty"),
                        },
                    },
                    ["invoice_no"] = new JsonObject { ["type"] = "string" },
                }, "items"));
            list.Add(Fn("propose_adjust_stock",
                "Prepare a stock batch correction (e.g. damaged, expired, stock count) for the owner to confirm.",
                new JsonObject
                {
                    ["product"] = new JsonObject { ["type"] = "string", ["description"] = "Product name or barcode" },
                    ["change"] = new JsonObject { ["type"] = "integer", ["description"] = "Positive or negative units (e.g. -2 or +5)" },
                    ["reason"] = new JsonObject { ["type"] = "string", ["description"] = "Short reason such as damaged, expired or stock count" },
                    ["batch_no"] = new JsonObject { ["type"] = "string", ["description"] = "Optional batch number" },
                }, "product", "change", "reason"));
            list.Add(Fn("get_profit", "Profit between two dates: sales, cost of goods (from the batches sold) and profit, also per product.",
                new JsonObject { ["from_date"] = Date("First day"), ["to_date"] = Date("Last day") }, "from_date", "to_date"));
        }
        return list;
    }

    /// <summary>Runs one tool. Bad arguments come back as text the AI can read and correct.</summary>
    public async Task<string> RunAsync(string name, string argumentsJson, Actor actor, CancellationToken ct, ICollection<AiAction>? proposals = null)
    {
        if (argumentsJson.Length > 64_000) return Error("arguments exceed the tool limit");
        JsonObject args;
        try
        {
            if (JsonNode.Parse(string.IsNullOrWhiteSpace(argumentsJson) ? "{}" : argumentsJson) is not JsonObject parsed)
                return Error("arguments must be a JSON object");
            args = parsed;
        }
        catch (JsonException) { return Error("arguments are not valid JSON"); }

        try
        {
            switch (name)
            {
                case "propose_create_products" or "propose_update_product" or "propose_add_stock" or "propose_remove_product" or "propose_create_category" or "propose_adjust_stock":
                {
                    if (!actor.IsOwner) return Error("only the owner can change products or stock; tell the person to ask the owner");
                    if (proposals is null) return Error("changes are not possible here");
                    if (proposals.Count >= 5) return Error("review the pending changes before proposing more");
                    AiAction action = name switch
                    {
                        "propose_create_category" => AssistantActions.BuildCategory(args),
                        "propose_create_products" => AssistantActions.BuildCreate(args),
                        "propose_update_product" => await actions.BuildUpdateAsync(args, ct),
                        "propose_remove_product" => await actions.BuildRemoveAsync(args, ct),
                        "propose_adjust_stock" => await actions.BuildAdjustStockAsync(args, ct),
                        _ => await actions.BuildAddStockAsync(args, ct),
                    };
                    proposals.Add(action);
                    return Json(new
                    {
                        status = "waiting_for_confirmation",
                        card = action.Title,
                        details = action.Lines,
                        instruction = "Nothing is saved yet. Tell the person in one short sentence to check the card below and press Confirm.",
                    });
                }
                case "open_screen":
                {
                    var link = ScreenLink(Text(args, "target"), actor);
                    return link is null ? Error("that screen is unavailable for this role") : Json(new { target = link.Target });
                }
                case "get_expiring_stock":
                {
                    var days = Math.Clamp(Int(args, "days") ?? 30, 1, 90);
                    var rows = await catalog.ExpiringAsync(days, ct);
                    return Json(new { count = rows.Count, batches = rows.Take(30).Select(r => new
                    {
                        product = r.ProductName, expiry = Iso(r.ExpiryDate), quantity = r.QtyOnHand, days_left = r.DaysLeft,
                    }) });
                }
                case "get_categories":
                {
                    var rows = await catalog.CategoriesAsync(ct);
                    return Json(new { count = rows.Count, categories = rows.Take(50).Select(r => new { name = r.Name, products = r.ProductCount }) });
                }
                case "get_sales_summary":
                {
                    var (from, to) = Range(args);
                    var s = await reports.SummaryAsync(from, to, ct: ct);
                    return Json(new
                    {
                        today = Iso(clock.Today), from = Iso(from), to = Iso(to), bills = s.Bills, voided_bills = s.VoidedBills, units_sold = s.Units,
                        sales = M(s.Sales), discounts = M(s.Discounts), average_bill = M(s.AverageBill),
                        by_payment = s.ByPayment.Select(p => new { method = p.Label, bills = p.Bills, amount = M(p.Amount) }),
                        by_cashier = actor.IsOwner ? s.ByCashier.Take(30).Select(c => new { cashier = c.Label, bills = c.Bills, amount = M(c.Amount) }) : null,
                    });
                }
                case "get_product_sales":
                {
                    var (id, productName) = await actions.ResolveProductAsync(Text(args, "product"), ct);
                    var from = Text(args, "from_date") is not null ? ParseDate(args, "from_date") : clock.Today.AddDays(-29);
                    var to = Text(args, "to_date") is not null ? ParseDate(args, "to_date") : clock.Today;
                    if (to < from) (from, to) = (to, from);
                    if (to.DayNumber - from.DayNumber > 366) throw new ArgumentException("the range can be at most one year");
                    var s = await reports.SummaryAsync(from, to, productId: id, ct: ct);
                    return Json(new
                    {
                        product = productName,
                        from = Iso(from),
                        to = Iso(to),
                        bills = s.Bills,
                        units_sold = s.Units,
                        sales = M(s.Sales),
                        discounts = M(s.Discounts),
                        profit = actor.IsOwner ? M(s.Profit) : null,
                    });
                }
                case "get_top_products":
                {
                    var (from, to) = Range(args);
                    var limit = Math.Clamp(Int(args, "limit") ?? 10, 1, 30);
                    var rows = await reports.ByProductAsync(from, to, limit, ct);
                    return Json(new { from = Iso(from), to = Iso(to), products = rows.Select(r => new { name = r.Name, units = r.Units, sales = M(r.Sales) }) });
                }
                case "get_low_stock":
                {
                    var rows = await catalog.LowStockCountsAsync(ct);
                    return Json(new { count = rows.Count, products = rows.Take(30).Select(r => new { name = r.Name, stock = r.StockQty, reorder_level = r.ReorderLevel }) });
                }
                case "search_product":
                {
                    var text = Text(args, "name_or_barcode")?.Trim() ?? "";
                    if (text.Length is 0 or > 200) return Error("name_or_barcode must be between 1 and 200 characters");
                    var rows = await catalog.SearchAsync(text, limit: 8, ct: ct);
                    var result = new List<object>();
                    foreach (var r in rows)
                    {
                        var item = await sales.GetBillingItemAsync(r.Id, ct);
                        var prices = item?.PriceOptions;
                        result.Add(new
                        {
                            name = r.Name, barcode = r.Barcode, category = r.Category, price = M(prices is { Count: > 0 } ? prices[0].Price : r.SellingPrice),
                            stock = r.StockQty, generic_name = r.GenericName,
                            prices_on_hand = prices?.Take(15).Select(p => new { price = M(p.Price), qty = p.QtyAvailable }),
                        });
                    }
                    return Json(new { found = result.Count, products = result });
                }
                case "get_profit":
                {
                    if (!actor.IsOwner) return Error("only the owner can see profit");
                    var (from, to) = Range(args);
                    var s = await reports.SummaryAsync(from, to, ct: ct);
                    var rows = await reports.ByProductAsync(from, to, 10, ct);
                    return Json(new
                    {
                        from = Iso(from), to = Iso(to), sales = M(s.Sales), cost_of_goods = M(s.Cost), profit = M(s.Profit), margin_percent = s.MarginPercent,
                        top_products = rows.Select(r => new { name = r.Name, sales = M(r.Sales), profit = M(r.Profit) }),
                    });
                }
                case "get_bill":
                {
                    var billNo = Int(args, "bill_number") ?? 0;
                    if (billNo <= 0) return Error("give a positive bill number");
                    var bill = await sales.FindByNumberAsync(billNo, ct);
                    if (bill is null) return Json(new { found = false, bill_number = billNo });
                    return Json(new
                    {
                        found = true,
                        bill_number = bill.Number,
                        status = bill.Status.ToString(),
                        date = bill.CreatedAtLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        cashier = bill.Cashier,
                        note = bill.Note,
                        subtotal = M(bill.Subtotal),
                        discounts = M(bill.LineDiscountTotal + bill.BillDiscountAmount),
                        total = M(bill.Total),
                        paid = M(bill.Paid),
                        change = M(bill.Change),
                        lines = bill.Lines.Select(l => new { name = l.Name, qty = l.Qty, unit_price = M(l.UnitPrice), total = M(l.LineTotal) }),
                        payments = bill.Payments.Select(p => new { method = SaleService.MethodName(p.Method), amount = M(p.Amount) }),
                    });
                }
                case "list_bills":
                {
                    var (from, to) = RangeOrToday(args, clock.Today);
                    var limit = Math.Clamp(Int(args, "limit") ?? 20, 1, 50);
                    var search = Text(args, "search")?.Trim();
                    var rows = await sales.ListAsync(from, to, string.IsNullOrWhiteSpace(search) ? null : search, take: limit, ct: ct);
                    return Json(new
                    {
                        from = Iso(from),
                        to = Iso(to),
                        count = rows.Count,
                        bills = rows.Select(b => new
                        {
                            bill_number = b.Number,
                            status = b.Status.ToString(),
                            date = b.CreatedAtLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                            cashier = b.Cashier,
                            units = b.Units,
                            methods = b.Methods,
                            total = M(b.Total),
                        }),
                    });
                }
                case "get_held_bills":
                {
                    if (billStore is null) return Error("held bills are unavailable here");
                    var rows = await billStore.HeldAsync(ct);
                    return Json(new
                    {
                        count = rows.Count,
                        held_bills = rows.Take(25).Select(h => new
                        {
                            label = h.Label,
                            held_by = h.HeldBy,
                            items = h.ItemCount,
                            total = M(h.Total),
                            held_at = h.CreatedAtLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        }),
                    });
                }
                case "get_stock_summary":
                {
                    var rows = await reports.StockAsync(ct);
                    var totalUnits = rows.Sum(r => r.Qty);
                    var valueAtPrice = rows.Sum(r => r.ValueAtPrice);
                    var valueAtCost = actor.IsOwner ? rows.Sum(r => r.ValueAtCost) : (decimal?)null;
                    return Json(new
                    {
                        products = rows.Count,
                        out_of_stock = rows.Count(r => r.Qty <= 0),
                        total_units = totalUnits,
                        value_at_price = M(valueAtPrice),
                        value_at_cost = valueAtCost is { } c ? M(c) : null,
                        potential_profit = valueAtCost is { } cp ? M(valueAtPrice - cp) : null,
                        top_categories = rows.GroupBy(r => r.Category).Select(g => new { category = g.Key, units = g.Sum(x => x.Qty), value = M(g.Sum(x => x.ValueAtPrice)) })
                            .OrderByDescending(g => g.units).Take(10),
                    });
                }
                case "get_suppliers":
                {
                    var suppliers = await catalog.SuppliersAsync(ct: ct);
                    var receipts = stockEntry is null ? [] : await stockEntry.ListAsync(10, ct);
                    return Json(new
                    {
                        count = suppliers.Count,
                        suppliers = suppliers.Take(30).Select(s => new { name = s.Name, phone = s.Phone, address = s.Address }),
                        recent_deliveries = receipts.Select(r => new { number = r.Number, supplier = r.Supplier, date = Iso(r.InvoiceDate), lines = r.Lines, total_cost = actor.IsOwner ? M(r.Total) : null }),
                    });
                }
                case "get_change_log":
                {
                    var (from, to) = RangeOrToday(args, clock.Today);
                    var search = Text(args, "search")?.Trim();
                    var rows = actor.IsOwner && !string.IsNullOrWhiteSpace(search)
                        ? await reports.ActivityAsync(from, to, search, ct)
                        : await reports.ChangesAsync(from, to, ct);
                    return Json(new
                    {
                        from = Iso(from),
                        to = Iso(to),
                        count = rows.Count,
                        entries = rows.Take(30).Select(c => new
                        {
                            when = c.AtLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                            action = c.Action,
                            who = c.User,
                            summary = c.Summary,
                            old_value = c.OldValue,
                            new_value = c.NewValue,
                        }),
                    });
                }
                case "get_product_batches":
                {
                    var (id, _) = await actions.ResolveProductAsync(Text(args, "product"), ct);
                    var detail = await catalog.GetAsync(id, ct);
                    if (detail is null) return Json(new { found = false });
                    return Json(new
                    {
                        found = true,
                        product = detail.Name,
                        total_stock = detail.StockQty,
                        batches = detail.Batches.Select(b => new
                        {
                            batch_no = b.BatchNo ?? "(default)",
                            qty_on_hand = b.QtyOnHand,
                            expiry = b.ExpiryDate is { } d ? Iso(d) : null,
                            selling_price = M(b.SellingPrice),
                            cost_price = actor.IsOwner ? M(b.CostPrice) : null,
                        }),
                    });
                }
                case "get_shop_info":
                {
                    if (settings is null) return Error("shop settings are unavailable here");
                    var shop = await settings.GetAsync<ShopSettings>(ShopSettings.Key, ct);
                    var printer = await settings.GetAsync<PrinterSettings>(PrinterSettings.Key, ct);
                    var backup = await settings.GetAsync<BackupSettings>(BackupSettings.Key, ct);
                    var aiCfg = await settings.GetAsync<AiSettings>(AiSettings.Key, ct);
                    return Json(new
                    {
                        shop_name = shop.Name,
                        phone = shop.Phone,
                        address = shop.Address,
                        currency = "Rs (Sri Lankan Rupee)",
                        printer_mode = printer.Mode.ToString(),
                        paper_width_mm = printer.CharsPerLine <= 36 ? 58 : 80,
                        daily_backup = backup.DailyBackup,
                        ai_provider = AiProviders.Get(aiCfg.Provider).Name,
                    });
                }
                default:
                    return Error($"there is no tool called {name}");
            }
        }
        catch (Exception ex) when (ex is ArgumentException or PosException)
        {
            return Error(ex.Message);
        }
    }

    private static (DateOnly From, DateOnly To) RangeOrToday(JsonObject args, DateOnly today)
    {
        var hasFrom = !string.IsNullOrWhiteSpace(Text(args, "from_date"));
        var hasTo = !string.IsNullOrWhiteSpace(Text(args, "to_date"));
        if (!hasFrom && !hasTo) return (today, today);
        var from = hasFrom ? ParseDate(args, "from_date") : ParseDate(args, "to_date");
        var to = hasTo ? ParseDate(args, "to_date") : today;
        if (to < from) (from, to) = (to, from);
        if (to.DayNumber - from.DayNumber > 366) throw new ArgumentException("the range can be at most one year");
        return (from, to);
    }

    private static (DateOnly From, DateOnly To) Range(JsonObject args)
    {
        var from = ParseDate(args, "from_date");
        var to = ParseDate(args, "to_date");
        if (to < from) (from, to) = (to, from);
        if (to.DayNumber - from.DayNumber > 366) throw new ArgumentException("the range can be at most one year");
        return (from, to);
    }

    private static DateOnly ParseDate(JsonObject args, string key)
    {
        var text = Text(args, key);
        return DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d
            : throw new ArgumentException($"{key} must be a date like 2026-11-13");
    }

    private static string? Text(JsonObject args, string key) =>
        args[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static int? Int(JsonObject args, string key) =>
        args[key] is JsonValue v && (v.TryGetValue<int>(out var i) || (v.TryGetValue<string>(out var s) && int.TryParse(s, CultureInfo.InvariantCulture, out i))) ? i : null;

    private static readonly JsonSerializerOptions CompactJson = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    private static string M(decimal v) => "Rs " + Money.Format(v);
    private static string Iso(DateOnly d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private static string Json(object o) => JsonSerializer.Serialize(o, CompactJson);
    private static string Error(string message) => Json(new { error = message });
}
