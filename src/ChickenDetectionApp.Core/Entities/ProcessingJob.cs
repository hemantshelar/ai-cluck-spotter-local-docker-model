using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Entities;

/// <summary>
/// Represents a processing job for image detection
/// </summary>
public class ProcessingJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ImagePath { get; set; } = string.Empty;
    public DetectionRequest Request { get; set; } = new();
    public DetectionStatus Status { get; set; } = DetectionStatus.Pending;
    public DetectionResult? Result { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public int MaxRetries { get; set; } = 3;
    public TimeSpan ProcessingTime { get; set; }
    public string? CorrelationId { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
