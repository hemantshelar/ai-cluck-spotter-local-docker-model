namespace ChickenDetectionApp.Core.ValueObjects;

/// <summary>
/// Represents the type of detection to perform using GPT models
/// </summary>
public enum DetectionType
{
    /// <summary>
    /// Count specific objects (e.g., "How many chickens?")
    /// </summary>
    ChickenCount,
    
    /// <summary>
    /// Check for presence of objects (e.g., "Is there a dog? YES/NO")
    /// </summary>
    ObjectPresence,
    
    /// <summary>
    /// General object detection and identification
    /// </summary>
    GeneralDetection,
    
    /// <summary>
    /// Custom prompt-based detection
    /// </summary>
    Custom
}

/// <summary>
/// Represents the status of a detection operation
/// </summary>
public enum DetectionStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Timeout,
    Cancelled
}

/// <summary>
/// Represents the status of a Docker model
/// </summary>
public enum ModelStatus
{
    Unknown,
    Available,
    Unavailable,
    Error,
    Starting,
    Stopping
}
