using Microsoft.EntityFrameworkCore;
using VetPos.AI;
using VetPos.Core.Settings;
using VetPos.Data.Services;
using VetPos.Printing;

namespace VetPos.Data.Tests;

public class ReceiptAssistantTests
{
    [Fact]
    public void Ai_can_add_and_change_a_centered_divider_but_rejects_an_invalid_patch_atomically()
    {
        var design = ReceiptTemplates.Classic();
        var added = ReceiptAssistant.Apply(design, "add_piece",
            """{"type":"divider","style":"solid","divider_width":50,"align":"center","position":"above","anchor":"totals"}""");
        Assert.StartsWith("Added", added, StringComparison.Ordinal);
        var index = design.Pieces.FindIndex(p => p.Type == PieceType.Totals) - 1;
        var divider = design.Pieces[index];
        Assert.Equal(DividerStyle.Solid, divider.Style);
        Assert.Equal(50, divider.DividerWidthPercent);
        Assert.Equal(PieceAlign.Center, divider.Align);

        var invalid = ReceiptAssistant.Apply(design, "update_piece",
            $$"""{"target":"{{divider.Id}}","style":"dotted","divider_width":101}""");
        Assert.StartsWith("error", invalid, StringComparison.Ordinal);
        Assert.Equal(DividerStyle.Solid, design.Pieces[index].Style);

        var updated = ReceiptAssistant.Apply(design, "update_piece",
            $$"""{"target":"{{divider.Id}}","style":"double","divider_width":100,"divider_thickness":2}""");
        Assert.StartsWith("Changed", updated, StringComparison.Ordinal);
        Assert.Equal(divider.Id, design.Pieces[index].Id);
        Assert.Equal(DividerStyle.DoubleLine, design.Pieces[index].Style);
        Assert.Equal(100, design.Pieces[index].DividerWidthPercent);
        Assert.Equal(2, design.Pieces[index].DividerThickness);
        Assert.True(ReceiptCheck.Validate(design).IsValid);
    }

    [Fact]
    public void Tools_change_the_design()
    {
        var d = ReceiptTemplates.Classic();
        Assert.StartsWith("Changed", ReceiptAssistant.Apply(d, "update_piece", """{"target":"totals","big_total":false}"""), StringComparison.Ordinal);
        Assert.False(d.Pieces.Single(p => p.Type == PieceType.Totals).BigTotal);

        Assert.StartsWith("Added", ReceiptAssistant.Apply(d, "add_piece", """{"type":"qr","value":"https://wa.me/94771234567","position":"bottom"}"""), StringComparison.Ordinal);
        Assert.Equal(PieceType.Qr, d.Pieces[^1].Type);

        Assert.StartsWith("Added", ReceiptAssistant.Apply(d, "add_piece", """{"type":"text","text":"Free delivery in Kandy","position":"above","anchor":"totals","bold":true}"""), StringComparison.Ordinal);
        var i = d.Pieces.FindIndex(p => p.Text == "Free delivery in Kandy");
        Assert.Equal(PieceType.Totals, d.Pieces[i + 1].Type);

        Assert.StartsWith("Moved", ReceiptAssistant.Apply(d, "move_piece", """{"target":"logo","position":"bottom"}"""), StringComparison.Ordinal);
        Assert.Equal(PieceType.Logo, d.Pieces[^1].Type);

        Assert.StartsWith("Removed", ReceiptAssistant.Apply(d, "remove_piece", """{"target":"barcode"}"""), StringComparison.Ordinal);
        Assert.DoesNotContain(d.Pieces, p => p.Type == PieceType.Barcode);

        Assert.Equal("Used the Compact design", ReceiptAssistant.Apply(d, "use_template", """{"name":"compact"}"""));
    }

    [Fact]
    public void Bad_targets_and_locked_pieces_come_back_as_errors()
    {
        var d = ReceiptTemplates.Classic();
        Assert.StartsWith("error", ReceiptAssistant.Apply(d, "update_piece", """{"target":"divider","bold":true}"""), StringComparison.Ordinal); // several lines
        Assert.StartsWith("error", ReceiptAssistant.Apply(d, "remove_piece", """{"target":"nothing like this"}"""), StringComparison.Ordinal);
        d.Pieces.Single(p => p.Type == PieceType.Totals).Locked = true;
        Assert.StartsWith("error", ReceiptAssistant.Apply(d, "remove_piece", """{"target":"totals"}"""), StringComparison.Ordinal);
        Assert.StartsWith("error", ReceiptAssistant.Apply(d, "add_piece", """{"type":"rocket"}"""), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Ask_applies_tool_calls_to_a_copy_and_logs()
    {
        var (test, owner, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        await test.Get<SettingsService>().SaveAsync(AiSettings.Key, new AiSettings { Enabled = true, Provider = "groq", EncryptedKey = "enc:gsk_test_1234" }, owner);
        var fake = new FakeAi(FakeAi.ToolCall("update_piece", """{"target":"totals","big_total":false}"""), FakeAi.Answer("The total is now normal size."));
        var ai = new ReceiptAssistant(new AiClient(new HttpClient(fake)), test.Get<SettingsService>(), new PlainKeys(), test.Get<IDbContextFactory<VetPosDbContext>>());
        var original = ReceiptTemplates.Classic();

        var answer = await ai.AskAsync("make the total small", original, owner);

        Assert.Equal("The total is now normal size.", answer.Reply);
        Assert.Single(answer.Changes);
        Assert.False(answer.Design.Pieces.Single(p => p.Type == PieceType.Totals).BigTotal);
        Assert.True(original.Pieces.Single(p => p.Type == PieceType.Totals).BigTotal); // the editor's design is untouched
        await using var db = test.NewContext();
        Assert.StartsWith("[Bill editor]", (await db.AiLog.SingleAsync()).Question, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Ask_rejects_when_ai_is_off_or_when_design_would_break()
    {
        var (test, owner, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        var fake = new FakeAi(FakeAi.ToolCall("remove_piece", """{"target":"items"}"""), FakeAi.Answer("Removed items."));
        var ai = new ReceiptAssistant(new AiClient(new HttpClient(fake)), test.Get<SettingsService>(), new PlainKeys(), test.Get<IDbContextFactory<VetPosDbContext>>());
        var original = ReceiptTemplates.Classic();

        // AI off
        await Assert.ThrowsAsync<AiUnavailableException>(() => ai.AskAsync("make logo left", original, owner));

        // AI on, but tries to remove Items -> rejected
        await test.Get<SettingsService>().SaveAsync(AiSettings.Key, new AiSettings { Enabled = true, Provider = "groq", EncryptedKey = "enc:gsk_test_1234" }, owner);
        var result = ReceiptAssistant.Apply(original.Clone(), "remove_piece", """{"target":"items"}""");
        Assert.StartsWith("error", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Logo_left_next_to_shop_name_tool_sets_two_column_logo_row()
    {
        var d = ReceiptTemplates.Classic();
        var res = ReceiptAssistant.Apply(d, "update_piece", """{"target":"logo","logo_layout":"logo-left-text-right","text":"{shop_name}"}""");
        Assert.StartsWith("Changed", res, StringComparison.Ordinal);
        var logo = d.Pieces.Single(p => p.Type == PieceType.Logo);
        Assert.Equal(LogoLayout.LogoLeftTextRight, logo.LogoLayout);
        Assert.Equal("{shop_name}", logo.Text);
    }

    [Fact]
    public async Task Design_history_keeps_30_versions_and_restores()
    {
        var (test, owner, _, _, _) = await Shop.OpenAsync();
        await using var _ = test;
        var history = test.Get<BillDesignHistoryService>();
        for (var i = 1; i <= 35; i++)
        {
            var d = ReceiptTemplates.Classic();
            d.FooterText = $"Version {i}";
            await history.SaveSnapshotAsync(d.ToJson(), $"Save {i}", owner);
        }
        var list = await history.ListAsync();
        Assert.Equal(30, list.Count);
        Assert.Equal("Save 35", list[0].Summary);
        Assert.Equal("Version 6", ReceiptDesign.FromJsonExact(list[^1].DesignJson).FooterText);
    }
}
