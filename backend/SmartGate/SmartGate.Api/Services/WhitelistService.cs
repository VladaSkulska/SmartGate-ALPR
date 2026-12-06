using Microsoft.EntityFrameworkCore;
using SmartGate.Api.Data;
using SmartGate.Api.Data.Entities;
using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public class WhitelistValidationException(string message, bool isConflict = false) : Exception(message)
{
    public bool IsConflict { get; } = isConflict;
}

public record WhitelistPage(List<WhitelistPlate> Items, int Page, int PageSize, int Total);

public class WhitelistService(AppDbContext db, PlateNormalizer normalizer)
{
    public Task<List<WhitelistPlate>> ListAsync(CancellationToken ct = default) =>
        db.WhitelistPlates.AsNoTracking().OrderBy(p => p.PlateNumber).ToListAsync(ct);

    public const int PageSize = 25;

    public async Task<WhitelistPage> PageAsync(int page, CancellationToken ct = default)
    {
        var total = await db.WhitelistPlates.CountAsync(ct);
        page = Math.Clamp(page, 1, Math.Max(1, (total + PageSize - 1) / PageSize));

        var items = await db.WhitelistPlates.AsNoTracking()
            .OrderBy(p => p.PlateNumber)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(ct);
        return new WhitelistPage(items, page, PageSize, total);
    }

    public async Task<int> PageOfAsync(string plateNumber, CancellationToken ct = default) =>
        await db.WhitelistPlates.CountAsync(p => string.Compare(p.PlateNumber, plateNumber) < 0, ct) / PageSize + 1;

    public Task<WhitelistPlate?> GetAsync(int id, CancellationToken ct = default) =>
        db.WhitelistPlates.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<WhitelistPlate> AddAsync(WhitelistRequest request, CancellationToken ct = default)
    {
        var entry = new WhitelistPlate { CreatedAt = DateTime.UtcNow };
        await ApplyAsync(entry, request, ct);
        db.WhitelistPlates.Add(entry);
        await db.SaveChangesAsync(ct);
        return entry;
    }

    public async Task<WhitelistPlate?> UpdateAsync(int id, WhitelistRequest request, CancellationToken ct = default)
    {
        var entry = await db.WhitelistPlates.FindAsync([id], ct);
        if (entry is null) return null;
        await ApplyAsync(entry, request, ct);
        await db.SaveChangesAsync(ct);
        return entry;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        return await db.WhitelistPlates.Where(p => p.Id == id).ExecuteDeleteAsync(ct) > 0;
    }

    private async Task ApplyAsync(WhitelistPlate entry, WhitelistRequest request, CancellationToken ct)
    {
        var plate = normalizer.NormalizeTyped(request.PlateNumber);
        if (!plate.IsValidFormat)
            throw new WhitelistValidationException(
                $"«{plate.Text}» не схожий на номер: потрібно 2 літери, 4 цифри, 2 літери. " +
                $"На номерах використовуються лише літери {string.Join(" ", PlateNormalizer.PlateLetters.ToCharArray())}.");

        var validFrom = ToUtc(request.ValidFrom);
        var validUntil = ToUtc(request.ValidUntil);
        if (validFrom > validUntil)
            throw new WhitelistValidationException("Початок дії пізніший за кінець дії");

        var duplicate = await db.WhitelistPlates
            .AnyAsync(p => p.PlateNumber == plate.Text && p.Id != entry.Id, ct);
        if (duplicate)
            throw new WhitelistValidationException("Цей номер уже є в білому списку", isConflict: true);

        entry.PlateNumber = plate.Text;
        entry.OwnerName = string.IsNullOrWhiteSpace(request.OwnerName) ? null : request.OwnerName.Trim();
        entry.ValidFrom = validFrom;
        entry.ValidUntil = validUntil;
        entry.IsActive = request.IsActive;
    }

    private static DateTime? ToUtc(DateTime? value) => value?.Kind switch
    {
        null => null,
        DateTimeKind.Utc => value,
        _ => value.Value.ToUniversalTime(),
    };
}
