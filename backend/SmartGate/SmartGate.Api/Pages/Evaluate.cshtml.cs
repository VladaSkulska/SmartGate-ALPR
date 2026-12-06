using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartGate.Api.Services;

namespace SmartGate.Api.Pages;

public class EvaluateModel(EvaluationService evaluation) : PageModel
{
    public EvalSetup Setup { get; private set; } = null!;
    public EvalReport? Report { get; private set; }

    [BindProperty]
    public bool Warmup { get; set; } = true;

    public void OnGet()
    {
        Setup = evaluation.Inspect();
    }

    public async Task OnPostAsync(CancellationToken ct)
    {
        Report = await evaluation.RunAsync(Warmup, ct);
        Setup = evaluation.Inspect();
    }
}
