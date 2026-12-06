namespace SmartGate.Api.Models;

// Found=false with DetConfidence set means: a plate was detected, but OCR couldn't read it.
public record MlRecognitionResult(
    bool Found,
    string? RawText,
    int[]? BoundingBox,
    double? DetConfidence,
    double? OcrConfidence,
    double[]? CharConfidences,
    int InferenceTimeMs);
