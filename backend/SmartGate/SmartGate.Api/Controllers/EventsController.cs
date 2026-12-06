using Microsoft.AspNetCore.Mvc;
using SmartGate.Api.Services;

namespace SmartGate.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(EventService events) : ControllerBase
{
    [HttpGet]
    public Task<EventPage> List(DateOnly? from, DateOnly? to, string? plate, bool? granted,
                                int page = 1,
                                [FromQuery(Name = "page_size")] int pageSize = EventService.DefaultPageSize,
                                CancellationToken ct = default) =>
        events.QueryAsync(new EventFilter(from, to, plate, granted), page, pageSize, ct);
}
