using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartGate.Api.Services;
using SmartGate.Api.Ui;

namespace SmartGate.Api.Pages;

public class EventsModel(EventService events) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? To { get; set; }
    [BindProperty(SupportsGet = true)] public string? Plate { get; set; }

    [BindProperty(SupportsGet = true)] public string? Status { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public EventPage Result { get; private set; } = null!;
    public Pager Pager => new(Result.Page, Result.PageSize, Result.Total, PageUrl);

    public bool IsFiltered =>
        From is not null || To is not null || !string.IsNullOrWhiteSpace(Plate) || !string.IsNullOrEmpty(Status);

    public async Task OnGetAsync(CancellationToken ct)
    {
        bool? granted = Status switch { "granted" => true, "denied" => false, _ => null };
        Result = await events.QueryAsync(new EventFilter(From, To, Plate, granted), PageNumber, ct: ct);
    }

    private string PageUrl(int page) => Url.Page("/Events", new
    {
        from = From?.ToString("yyyy-MM-dd"),
        to = To?.ToString("yyyy-MM-dd"),
        plate = string.IsNullOrWhiteSpace(Plate) ? null : Plate,
        status = string.IsNullOrEmpty(Status) ? null : Status,
        p = page == 1 ? (int?)null : page,
    })!;
}
