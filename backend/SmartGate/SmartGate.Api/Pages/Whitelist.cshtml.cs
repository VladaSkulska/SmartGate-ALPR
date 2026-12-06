using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartGate.Api.Models;
using SmartGate.Api.Services;
using SmartGate.Api.Ui;

namespace SmartGate.Api.Pages;

public class WhitelistModel(WhitelistService whitelist) : PageModel
{
    public class FormInput
    {
        public int? Id { get; set; }
        public string? PlateNumber { get; set; }
        public string? OwnerName { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public bool IsActive { get; set; } = true;
    }

    [BindProperty]
    public FormInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;

    public WhitelistPage Result { get; private set; } = null!;
    public Pager Pager => new(Result.Page, Result.PageSize, Result.Total, page => Url.Page("/Whitelist", new { p = page })!);
    public string? Error { get; private set; }

    [TempData]
    public string? Message { get; set; }

    public async Task<IActionResult> OnGetAsync(int? edit, CancellationToken ct)
    {
        if (edit is { } id)
        {
            var entry = await whitelist.GetAsync(id, ct);
            if (entry is null) return RedirectToPage(new { p = PageNumber });
            Input = new FormInput
            {
                Id = entry.Id,
                PlateNumber = entry.PlateNumber,
                OwnerName = entry.OwnerName,
                ValidFrom = entry.ValidFrom?.ToLocalTime(),
                ValidUntil = entry.ValidUntil?.ToLocalTime(),
                IsActive = entry.IsActive,
            };
        }
        Result = await whitelist.PageAsync(PageNumber, ct);
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync(CancellationToken ct)
    {
        var request = new WhitelistRequest
        {
            PlateNumber = Input.PlateNumber ?? "",
            OwnerName = Input.OwnerName,
            ValidFrom = Input.ValidFrom,
            ValidUntil = Input.ValidUntil,
            IsActive = Input.IsActive,
        };

        try
        {
            if (Input.Id is { } id)
            {
                var updated = await whitelist.UpdateAsync(id, request, ct);
                Message = updated is null ? "Запис уже видалено" : $"Збережено {updated.PlateNumber}";
                if (updated is not null) PageNumber = await whitelist.PageOfAsync(updated.PlateNumber, ct);
            }
            else
            {
                var added = await whitelist.AddAsync(request, ct);
                Message = $"Додано {added.PlateNumber}";
                PageNumber = await whitelist.PageOfAsync(added.PlateNumber, ct);
            }
            return RedirectToPage(new { p = PageNumber });
        }
        catch (WhitelistValidationException ex)
        {
            Error = ex.Message;
            Result = await whitelist.PageAsync(PageNumber, ct);
            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
    {
        Message = await whitelist.DeleteAsync(id, ct) ? "Запис видалено" : "Запис уже видалено";
        return RedirectToPage(new { p = PageNumber });
    }
}
