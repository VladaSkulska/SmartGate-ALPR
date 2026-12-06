using SmartGate.Api.Data.Entities;
using SmartGate.Api.Services;

namespace SmartGate.Api.Models;

public record EventDto(
    long Id,
    DateTime CapturedAt,
    string? RawText,
    string? PlateText,
    bool IsValidFormat,
    bool AccessGranted,
    string DecisionReason,
    double? Confidence,
    double? DetConfidence,
    double? OcrConfidence,
    int[]? BoundingBox,
    int? InferenceTimeMs,
    int ProcessingTimeMs,
    string ImageUrl)
{
    public static EventDto From(AccessEvent e) => new(
        e.Id,
        e.CapturedAt,
        e.RawText,
        e.PlateText,
        e.IsValidFormat,
        e.AccessGranted,
        e.DecisionReason,
        Services.Confidence.Combine(Round(e.DetConfidence), Round(e.OcrConfidence)),
        Round(e.DetConfidence),
        Round(e.OcrConfidence),
        e.BboxX1 is { } x1 && e.BboxY1 is { } y1 && e.BboxX2 is { } x2 && e.BboxY2 is { } y2 ? [x1, y1, x2, y2] : null,
        e.InferenceTimeMs,
        e.ProcessingTimeMs,
        ImageStorage.ToUrl(e.ImagePath));

    private static double? Round(float? value) => value is { } v ? Math.Round((double)v, 4) : null;
}
