using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Application.DTOs;

/// <summary>
/// Data Transfer Object for detection requests
/// </summary>
public class DetectionRequestDto
{
    public string ImagePath { get; set; } = string.Empty;
    public DetectionType DetectionType { get; set; } = DetectionType.ChickenCount;
    public List<string> TargetObjects { get; set; } = new();
    public string PreferredModel { get; set; } = string.Empty;
    public string CustomPrompt { get; set; } = string.Empty;
    public double ConfidenceThreshold { get; set; } = 0.7;
    public bool RequireStructuredResponse { get; set; } = true;
    public string? CorrelationId { get; set; }
    public TimeSpan? Timeout { get; set; }
    public Dictionary<string, string> AdditionalParameters { get; set; } = new();
}

/// <summary>
/// Data Transfer Object for detection responses
/// </summary>
public class DetectionResponseDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int ObjectCount { get; set; }
    public double Confidence { get; set; }
    public List<DetectedObjectDto> DetectedObjects { get; set; } = new();
    public string? ImageDescription { get; set; }
    public DateTime ProcessedAt { get; set; }
    public TimeSpan ProcessingTime { get; set; }
    public string? ModelUsed { get; set; }
    public string? PromptUsed { get; set; }
    public string? CorrelationId { get; set; }
}

/// <summary>
/// Data Transfer Object for detected objects
/// </summary>
public class DetectedObjectDto
{
    public string ObjectType { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Confidence { get; set; }
    public string? Location { get; set; }
    public List<string> Locations { get; set; } = new();
    public string? Notes { get; set; }
    public bool IsPresent { get; set; }
    public BoundingBoxDto? BoundingBox { get; set; }
}

/// <summary>
/// Data Transfer Object for bounding boxes
/// </summary>
public class BoundingBoxDto
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}
