namespace VetPos.App.Infrastructure;

public sealed record ShortcutEntry(string Key, string Description);

public sealed record ShortcutGroup(string Section, IReadOnlyList<ShortcutEntry> Keys);

/// <summary>
/// Single source of truth for VetPOS keyboard shortcuts (shown in F1 Help and Billing menus).
/// </summary>
public static class Shortcuts
{
    public const string Home = "Ctrl+0";
    public const string Billing = "Ctrl+1";
    public const string StockIn = "Ctrl+2";
    public const string Products = "Ctrl+3";
    public const string Reports = "Ctrl+4";
    public const string BillEditor = "Ctrl+5";
    public const string Settings = "Ctrl+6";
    public const string AiAssistant = "Ctrl+7";
    public const string Labels = "Ctrl+8";

    public const string CommandPalette = "Ctrl+K";
    public const string AiDrawer = "Ctrl+J";
    public const string ToggleSidebar = "Ctrl+B";
    public const string LockScreen = "Ctrl+L";
    public const string Logout = "Ctrl+Shift+L";
    public const string Help = "F1";

    // Billing page
    public const string ScanBox = "F2";
    public const string EditQty = "F3";
    public const string EditPrice = "F4";
    public const string LineDiscount = "F5";
    public const string BillDiscount = "F6";
    public const string PastBills = "F7";
    public const string HoldBill = "F8";
    public const string RecallHeld = "Ctrl+H";
    public const string RecallHeldAlt = "F9";
    public const string ReprintLast = "F10";
    public const string Pay = "F12";
    public const string NewBill = "Ctrl+N";
    public const string OpenLastBill = "Ctrl+L";
    public const string EditLastBill = "Ctrl+E";
    public const string AddCustomer = "Ctrl+K";
    public const string AddNote = "Ctrl+M";
    public const string ReturnItem = "Ctrl+R";
    public const string CheckPrice = "Ctrl+P";
    public const string OpenCashDrawer = "Ctrl+D";
    public const string ClearBill = "Ctrl+Del";
    public const string LockOrSwitch = "Ctrl+Shift+L";
    public const string ProductInfo = "Ctrl+I";
    public const string PickBatch = "Ctrl+B";

    public static IReadOnlyList<ShortcutGroup> AllGroups { get; } =
    [
        new("Everywhere", [
            new(CommandPalette, "Find any screen or action (Add customer in Billing)"),
            new(Home, "Home — overview, quick tiles and shop alerts"),
            new("Ctrl+1 … Ctrl+8", "Billing, Stock in, Products, Reports, Bill editor, Settings, AI, Labels"),
            new(AiDrawer, "AI assistant panel"),
            new(Help, "This shortcuts list"),
            new(LockScreen, "Lock the screen (in Billing: Open last bill)"),
            new(Logout, "Lock / switch cashier or log out"),
            new("Esc", "Close / cancel / back"),
            new("Enter", "OK in dialogs, next field in forms"),
        ]),
        new("Billing — Bill & Menu", [
            new("Type or scan", "Barcode adds at once; a name shows a list (↑↓ Enter)"),
            new("3*", "then scan or Enter: add 3"),
            new(ScanBox, "Back to the scan box"),
            new(NewBill, "New bill"),
            new(HoldBill, "Hold bill"),
            new($"{RecallHeld} / {RecallHeldAlt}", "Recall held bill"),
            new(OpenLastBill, "Open last bill (read-only)"),
            new(PastBills, "Past bills: find, reprint or edit"),
            new(ReprintLast, "Reprint last bill (COPY)"),
            new(EditLastBill, "Edit last bill (owner)"),
            new(BillDiscount, "Bill discount"),
            new(AddCustomer, "Add customer to bill"),
            new(AddNote, "Add note to bill"),
            new(ReturnItem, "Return / refund item"),
            new(CheckPrice, "Check product price"),
            new(OpenCashDrawer, "Open cash drawer (owner)"),
            new(ClearBill, "Clear bill (asks to confirm)"),
            new(Pay, "Pay and print"),
            new("Menu / Shift+F10", "Open right-click menu"),
        ]),
        new("Billing — Item Row", [
            new("↑ ↓", "Choose a line on the bill"),
            new("+ / −", "One more / one less"),
            new(EditQty, "Change quantity"),
            new(EditPrice, "Change price (this bill only)"),
            new(LineDiscount, "Item discount"),
            new("Del", "Remove item"),
            new(ProductInfo, "Product info (stock, batch, expiry)"),
            new(PickBatch, "Pick batch (medicine with expiry)"),
        ]),
        new("Paying (F12) & Forms", [
            new("C / K / B", "Cash / card / bank transfer"),
            new("Type amount, Enter", "Add the payment"),
            new(Pay, "Exact cash and finish"),
            new("Ctrl+S", "Save"),
            new("Tab / Enter", "Next field"),
        ]),
    ];
}
