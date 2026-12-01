using Microsoft.EntityFrameworkCore;
using VetPos.Core.Domain;
using VetPos.Core.Rules;

namespace VetPos.Data.Services;

public sealed record BillDesignSnapshot(int Id, string Summary, string DesignJson, DateTime CreatedAtLocal);

/// <summary>Keeps up to 30 snapshots of receipt designs so the owner can restore any past version.</summary>
public sealed class BillDesignHistoryService(IDbContextFactory<VetPosDbContext> dbFactory, ShopClock clock)
{
    public const int MaxVersions = 30;

    public async Task SaveSnapshotAsync(string designJson, string summary, Actor actor, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(designJson)) return;
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var latest = await db.BillDesignHistory.AsNoTracking().OrderByDescending(v => v.Id).FirstOrDefaultAsync(ct);
        if (latest is not null && latest.DesignJson == designJson) return;

        db.BillDesignHistory.Add(new BillDesignVersion
        {
            Summary = string.IsNullOrWhiteSpace(summary) ? "Saved design" : summary.Trim(),
            DesignJson = designJson,
            CreatedById = actor.Id,
        });
        await db.SaveChangesAsync(ct);

        var oldIds = await db.BillDesignHistory.OrderByDescending(v => v.Id).Skip(MaxVersions).Select(v => v.Id).ToListAsync(ct);
        if (oldIds.Count > 0)
            await db.BillDesignHistory.Where(v => oldIds.Contains(v.Id)).ExecuteDeleteAsync(ct);
    }

    public async Task<IReadOnlyList<BillDesignSnapshot>> ListAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var rows = await db.BillDesignHistory.AsNoTracking().OrderByDescending(v => v.Id).Take(MaxVersions).ToListAsync(ct);
        return rows.Select(v => new BillDesignSnapshot(v.Id, v.Summary, v.DesignJson, clock.ToLocal(v.CreatedAt))).ToList();
    }
}
