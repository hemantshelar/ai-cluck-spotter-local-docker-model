namespace ChickenDetectionApp.Application.DTOs;

/// <summary>
/// Data Transfer Object for detection configuration
/// </summary>
public class ConfigurationDto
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

/// <summary>
/// Data Transfer Object for Docker model information
/// </summary>
public class DockerModelDto
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime LastHealthCheck { get; set; }
    public string Status { get; set; } = "Unknown";
}

/// <summary>
/// Data Transfer Object for service configuration
/// </summary>
public class ServiceConfigurationDto
{
    public string WatchDirectory { get; set; } = string.Empty;
    public string[] SupportedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".bmp" };
    public string OutputDirectory { get; set; } = string.Empty;
    public bool EnableFileWatching { get; set; } = true;
    public bool EnableBatchProcessing { get; set; } = false;
    public int BatchSize { get; set; } = 10;
    public TimeSpan BatchInterval { get; set; } = TimeSpan.FromMinutes(5);
    public bool EnableLogging { get; set; } = true;
    public string LogLevel { get; set; } = "Information";
    public bool EnableHealthChecks { get; set; } = true;
    public TimeSpan HealthCheckInterval { get; set; } = TimeSpan.FromMinutes(1);
    public int MaxConcurrentJobs { get; set; } = 5;
    public TimeSpan JobTimeout { get; set; } = TimeSpan.FromMinutes(10);
    public bool EnableRetry { get; set; } = true;
    public int MaxRetries { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(30);
}
