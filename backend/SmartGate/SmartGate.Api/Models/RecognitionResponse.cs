namespace SmartGate.Api.Models;

public record RecognitionResponse
{
    public long EventId { get; init; }
    public DateTime Timestamp { get; init; }
    public bool Found { get; init; }

    public string? RawText { get; init; }

    public string? PlateText { get; init; }

    public bool IsValidFormat { get; init; }
    public bool AccessGranted { get; init; }
    public string DecisionReason { get; init; } = "";

    public double? Confidence { get; init; }
    public double? DetConfidence { get; init; }
    public double? OcrConfidence { get; init; }
    public double? WeakestCharConfidence { get; init; }

    public int[]? BoundingBox { get; init; }

    public int? InferenceTimeMs { get; init; }

    public int ProcessingTimeMs { get; init; }

    public string ImageUrl { get; init; } = "";

    public WhitelistInfo? Whitelist { get; init; }
}

public record WhitelistInfo(int Id, string? OwnerName, DateTime? ValidFrom, DateTime? ValidUntil, bool IsActive);
