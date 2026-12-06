namespace SmartGate.Api.Services;

public static class Confidence
{
    public static double? Combine(double? detection, double? ocr) =>
        detection is { } d && ocr is { } o ? Math.Round((d + o) / 2, 4) : null;
}
