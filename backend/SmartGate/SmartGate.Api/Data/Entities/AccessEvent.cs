namespace SmartGate.Api.Data.Entities;

// No FK to the whitelist on purpose: the log keeps the plate and decision as they were at that moment.
public class AccessEvent
{
    public long Id { get; set; }

    public DateTime CapturedAt { get; set; }

    public string? RawText { get; set; }

    public string? PlateText { get; set; }

    public bool IsValidFormat { get; set; }
    public bool AccessGranted { get; set; }

    public string DecisionReason { get; set; } = "";

    public float? DetConfidence { get; set; }
    public float? OcrConfidence { get; set; }

    public int? BboxX1 { get; set; }
    public int? BboxY1 { get; set; }
    public int? BboxX2 { get; set; }
    public int? BboxY2 { get; set; }

    public string ImagePath { get; set; } = "";

    public int? InferenceTimeMs { get; set; }
    public int ProcessingTimeMs { get; set; }
}
