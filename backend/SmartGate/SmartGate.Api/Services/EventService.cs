using Microsoft.EntityFrameworkCore;
using SmartGate.Api.Data;
using SmartGate.Api.Data.Entities;
using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public record EventFilter(DateOnly? From = null, DateOnly? To = null, string? Plate = null, bool? Granted = null);

public record EventPage(
    List<EventDto> Items,
    int Page,
    int PageSize,
    int Total,
    int Granted,
    double? AvgProcessingMs)
{
    public int Denied => Total - Granted;
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public int FirstIndex => Total == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastIndex => Math.Min(Page * PageSize, Total);
}

public class EventService(AppDbContext db, PlateNormalizer normalizer)
{
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 200;

    public async Task<EventPage> QueryAsync(EventFilter filter, int page = 1, int pageSize = DefaultPageSize,
                                            CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var query = Filtered(filter);

        var total = await query.CountAsync(ct);
        var granted = await query.CountAsync(e => e.AccessGranted, ct);
        double? avgMs = total > 0 ? await query.AverageAsync(e => (double)e.ProcessingTimeMs, ct) : null;

        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var rows = await query
            .OrderByDescending(e => e.CapturedAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new EventPage(rows.Select(EventDto.From).ToList(), page, pageSize, total, granted, avgMs);
    }

    private IQueryable<AccessEvent> Filtered(EventFilter filter)
    {
        var query = db.AccessEvents.AsNoTracking();

        if (filter.From is { } from)
        {
            var fromUtc = LocalMidnightUtc(from);
            query = query.Where(e => e.CapturedAt >= fromUtc);
        }
        if (filter.To is { } to)
        {
            var toUtc = LocalMidnightUtc(to.AddDays(1));
            query = query.Where(e => e.CapturedAt < toUtc);
        }
        if (!string.IsNullOrWhiteSpace(filter.Plate))
        {
            var part = normalizer.NormalizeTyped(filter.Plate).Text;
            if (part.Length > 0)
                query = query.Where(e => e.PlateText != null && e.PlateText.Contains(part));
        }
        if (filter.Granted is { } granted)
        {
            query = query.Where(e => e.AccessGranted == granted);
        }
        return query;
    }

    private static DateTime LocalMidnightUtc(DateOnly day) =>
        day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
}
