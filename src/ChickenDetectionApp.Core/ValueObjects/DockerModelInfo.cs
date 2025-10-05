namespace ChickenDetectionApp.Core.ValueObjects;

/// <summary>
/// Represents information about a Docker-hosted GPT model
/// </summary>
public class DockerModelInfo
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string ContainerId { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime LastHealthCheck { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Unknown";
    public string DockerEndpoint { get; set; } = string.Empty;
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxRetries { get; set; } = 3;
}
