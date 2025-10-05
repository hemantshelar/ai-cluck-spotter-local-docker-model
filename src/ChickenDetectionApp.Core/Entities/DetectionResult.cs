using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Entities;

/// <summary>
/// Represents the result of an image detection operation using GPT models
/// </summary>
public class DetectionResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int ObjectCount { get; set; }
    public double Confidence { get; set; }
    public List<DetectedObject> DetectedObjects { get; set; } = new();
    public string? ImageDescription { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan ProcessingTime { get; set; }
    public string? ModelUsed { get; set; }
    public string? PromptUsed { get; set; }
    public string? RawGptResponse { get; set; }
}

/// <summary>
/// Represents a single detected object in an image
/// </summary>
public class DetectedObject
{
    public string ObjectType { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Confidence { get; set; }
    public string? Location { get; set; }
    public List<string> Locations { get; set; } = new();
    public string? Notes { get; set; }
    public bool IsPresent { get; set; }
    public BoundingBox? BoundingBox { get; set; }
}

/// <summary>
/// Represents a bounding box for object location
/// </summary>
public class BoundingBox
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}
