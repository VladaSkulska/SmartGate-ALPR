using System.Diagnostics;
using SmartGate.Api.Data;
using SmartGate.Api.Data.Entities;
using SmartGate.Api.Models;

namespace SmartGate.Api.Services;

public class InvalidImageException(string message) : Exception(message);

public class RecognitionService(
    IMlClient ml,
    PlateNormalizer normalizer,
    AccessService access,
    ImageStorage storage,
    AppDbContext db,
    IConfiguration config,
    ILogger<RecognitionService> logger)
{
    public async Task<RecognitionResponse> ProcessAsync(Stream image, string fileName, CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var capturedAt = DateTime.UtcNow;

        var maxBytes = config.GetValue("Uploads:MaxFileSizeMb", 10) * 1024L * 1024L;
        using var buffer = new MemoryStream();
        await image.CopyToAsync(buffer, ct);
        if (buffer.Length == 0)
            throw new InvalidImageException("Файл порожній");
        if (buffer.Length > maxBytes)
            throw new InvalidImageException($"Файл більший за {maxBytes / 1024 / 1024} МБ");
        var (extension, contentType) = DetectImageType(buffer)
            ?? throw new InvalidImageException("Підтримуються лише JPEG і PNG");

        buffer.Position = 0;
        var imagePath = await storage.SaveAsync(buffer, extension, ct);

        try
        {
            return await RecognizeAndLogAsync(buffer, fileName, contentType, imagePath, capturedAt, stopwatch, ct);
        }
        catch
        {
            // No event was logged for this photo, so don't leave it on disk.
            storage.Delete(imagePath);
            throw;
        }
    }

    private async Task<RecognitionResponse> RecognizeAndLogAsync(
        MemoryStream buffer, string fileName, string contentType, string imagePath,
        DateTime capturedAt, Stopwatch stopwatch, CancellationToken ct)
    {
        MlRecognitionResult? result = null;
        try
        {
            buffer.Position = 0;
            result = await ml.RecognizeAsync(buffer, fileName, contentType, ct);
        }
        catch (MlServiceUnavailableException ex)
        {
            logger.LogWarning(ex, "ML service unavailable");
        }
        catch (MlImageRejectedException ex)
        {
            logger.LogInformation("ML service rejected the image: {Reason}", ex.Message);
            throw new InvalidImageException("Сервіс розпізнавання не зміг прочитати фото: файл пошкоджений або це не зображення");
        }

        var found = result?.Found == true;
        var plate = normalizer.NormalizeOcr(found ? result!.RawText : null);
        var confidence = found ? Confidence.Combine(result!.DetConfidence, result.OcrConfidence) : null;

        var weakestChar = result?.CharConfidences is { Length: > 0 } chars ? chars.Min() : (double?)null;

        var decision = result is null
            ? new AccessDecision(false, DecisionReasons.MlUnavailable)
            : await access.DecideAsync(found, plate, confidence, weakestChar, ct);

        var bbox = result?.BoundingBox is { Length: 4 } b ? b : null;
        var plateText = found ? Truncate(plate.Text, 16) : null;
        var processingMs = (int)stopwatch.ElapsedMilliseconds;

        var ev = new AccessEvent
        {
            CapturedAt = capturedAt,
            RawText = Truncate(result?.RawText, 32),
            PlateText = plateText,
            IsValidFormat = found && plate.IsValidFormat,
            AccessGranted = decision.Granted,
            DecisionReason = decision.Reason,
            DetConfidence = (float?)result?.DetConfidence,
            OcrConfidence = (float?)result?.OcrConfidence,
            BboxX1 = bbox?[0], BboxY1 = bbox?[1], BboxX2 = bbox?[2], BboxY2 = bbox?[3],
            ImagePath = imagePath,
            InferenceTimeMs = result?.InferenceTimeMs,
            ProcessingTimeMs = processingMs,
        };
        db.AccessEvents.Add(ev);
        await db.SaveChangesAsync(ct);

        return new RecognitionResponse
        {
            EventId = ev.Id,
            Timestamp = capturedAt,
            Found = found,
            RawText = result?.RawText,
            PlateText = plateText,
            IsValidFormat = ev.IsValidFormat,
            AccessGranted = decision.Granted,
            DecisionReason = decision.Reason,
            Confidence = confidence,
            DetConfidence = result?.DetConfidence,
            OcrConfidence = result?.OcrConfidence,
            WeakestCharConfidence = weakestChar,
            BoundingBox = bbox,
            InferenceTimeMs = result?.InferenceTimeMs,
            ProcessingTimeMs = processingMs,
            ImageUrl = ImageStorage.ToUrl(imagePath),
            Whitelist = decision.Entry is { } w
                ? new WhitelistInfo(w.Id, w.OwnerName, w.ValidFrom, w.ValidUntil, w.IsActive)
                : null,
        };
    }

    private static (string Extension, string ContentType)? DetectImageType(MemoryStream buffer)
    {
        var bytes = buffer.GetBuffer();
        if (buffer.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return (".jpg", "image/jpeg");
        if (buffer.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return (".png", "image/png");
        return null;
    }

    private static string? Truncate(string? s, int max) => s is null || s.Length <= max ? s : s[..max];
}
