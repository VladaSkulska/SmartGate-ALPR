using System.Text.RegularExpressions;
using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public partial class MockMlClient : IMlClient
{
    public async Task<MlRecognitionResult> RecognizeAsync(Stream image, string fileName, string contentType,
                                                          CancellationToken ct = default)
    {
        await Task.Delay(300, ct);

        var name = Path.GetFileNameWithoutExtension(fileName);
        if (name.Contains("noplate", StringComparison.OrdinalIgnoreCase))
            return new MlRecognitionResult(false, null, null, null, null, [], 210);

        var text = NonAlnum().Replace(name, "").ToUpperInvariant();
        if (text.Length is < 6 or > 12) text = "AA1234BI";

        return new MlRecognitionResult(
            Found: true,
            RawText: text,
            BoundingBox: [412, 530, 618, 585],
            DetConfidence: 0.93,
            OcrConfidence: 0.81,
            CharConfidences: [],
            InferenceTimeMs: 300);
    }

    [GeneratedRegex(@"[^\p{L}\p{Nd}]")]
    private static partial Regex NonAlnum();
}
