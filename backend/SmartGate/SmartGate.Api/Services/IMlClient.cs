using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public interface IMlClient
{
    Task<MlRecognitionResult> RecognizeAsync(Stream image, string fileName, string contentType,
                                             CancellationToken ct = default);
}

public class MlServiceUnavailableException(string message, Exception? inner = null)
    : Exception(message, inner);

public class MlImageRejectedException(string message) : Exception(message);
