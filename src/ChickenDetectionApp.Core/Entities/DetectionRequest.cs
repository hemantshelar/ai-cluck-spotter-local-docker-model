using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Entities;

/// <summary>
/// Represents a request for image detection using GPT models
/// </summary>
public class DetectionRequest
{
    public string ImagePath { get; set; } = string.Empty;
    public byte[]? ImageData { get; set; }
    public DetectionType DetectionType { get; set; } = DetectionType.ChickenCount;
    public List<string> TargetObjects { get; set; } = new();
    public string PreferredModel { get; set; } = string.Empty;
    public string CustomPrompt { get; set; } = string.Empty;
    public double ConfidenceThreshold { get; set; } = 0.7;
    public bool RequireStructuredResponse { get; set; } = true;
    public string? CorrelationId { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan? Timeout { get; set; }
    public Dictionary<string, string> AdditionalParameters { get; set; } = new();
}
