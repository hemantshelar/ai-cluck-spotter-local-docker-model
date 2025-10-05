namespace ChickenDetectionApp.Core.Entities;

/// <summary>
/// Represents configuration for the Windows Service
/// </summary>
public class ServiceConfiguration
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
