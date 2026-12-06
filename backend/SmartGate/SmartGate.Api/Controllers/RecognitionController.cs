using Microsoft.AspNetCore.Mvc;
using SmartGate.Api.Models;
using SmartGate.Api.Services;

namespace SmartGate.Api.Controllers;

[ApiController]
[Route("api/recognition")]
public class RecognitionController(RecognitionService recognition) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<RecognitionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<RecognitionResponse>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Recognize(IFormFile? image, CancellationToken ct)
    {
        if (image is null || image.Length == 0)
            return BadRequest(new { error = "Додайте фото в поле image" });

        try
        {
            await using var stream = image.OpenReadStream();
            var result = await recognition.ProcessAsync(stream, image.FileName, ct);
            return result.DecisionReason == DecisionReasons.MlUnavailable
                ? StatusCode(StatusCodes.Status503ServiceUnavailable, result)
                : Ok(result);
        }
        catch (InvalidImageException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
