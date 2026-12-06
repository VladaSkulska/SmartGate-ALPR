using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartGate.Api.Models;
using SmartGate.Api.Services;

namespace SmartGate.Api.Pages;

public class IndexModel(RecognitionService recognition) : PageModel
{
    [BindProperty]
    public IFormFile? Image { get; set; }

    public RecognitionResponse? Result { get; private set; }
    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task OnPostAsync(CancellationToken ct)
    {
        if (Image is null || Image.Length == 0)
        {
            Error = "Оберіть фото";
            return;
        }

        try
        {
            await using var stream = Image.OpenReadStream();
            Result = await recognition.ProcessAsync(stream, Image.FileName, ct);
        }
        catch (InvalidImageException ex)
        {
            Error = ex.Message;
        }
    }
}
