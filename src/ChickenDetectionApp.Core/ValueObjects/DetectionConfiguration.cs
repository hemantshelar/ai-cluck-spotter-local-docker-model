namespace ChickenDetectionApp.Core.ValueObjects;

/// <summary>
/// Represents configuration for GPT-based detection
/// </summary>
public class DetectionConfiguration
{
    public string ModelType { get; set; } = "DockerGpt";
    public string DefaultModel { get; set; } = string.Empty;
    public double ConfidenceThreshold { get; set; } = 0.7;
    public string[] SupportedFormats { get; set; } = { "jpg", "jpeg", "png", "bmp" };
    public string MaxImageSize { get; set; } = "10MB";
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxRetries { get; set; } = 3;
    public bool EnableLogging { get; set; } = true;
    public string LogLevel { get; set; } = "Information";
    public bool RequireStructuredResponse { get; set; } = true;
    public string DefaultPromptTemplate { get; set; } = string.Empty;
}
