using Microsoft.AspNetCore.Mvc;
using SmartGate.Api.Data.Entities;
using SmartGate.Api.Models;
using SmartGate.Api.Services;

namespace SmartGate.Api.Controllers;

[ApiController]
[Route("api/whitelist")]
public class WhitelistController(WhitelistService whitelist) : ControllerBase
{
    [HttpGet]
    public Task<List<WhitelistPlate>> List(CancellationToken ct) => whitelist.ListAsync(ct);

    [HttpPost]
    [ProducesResponseType<WhitelistPlate>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Add(WhitelistRequest request, CancellationToken ct)
    {
        try
        {
            var entry = await whitelist.AddAsync(request, ct);
            return Created($"/api/whitelist/{entry.Id}", entry);
        }
        catch (WhitelistValidationException ex)
        {
            return Error(ex);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<WhitelistPlate>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, WhitelistRequest request, CancellationToken ct)
    {
        try
        {
            var entry = await whitelist.UpdateAsync(id, request, ct);
            return entry is null ? NotFound(new { error = "Запис не знайдено" }) : Ok(entry);
        }
        catch (WhitelistValidationException ex)
        {
            return Error(ex);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await whitelist.DeleteAsync(id, ct) ? NoContent() : NotFound(new { error = "Запис не знайдено" });

    private IActionResult Error(WhitelistValidationException ex) =>
        ex.IsConflict ? Conflict(new { error = ex.Message }) : BadRequest(new { error = ex.Message });
}
