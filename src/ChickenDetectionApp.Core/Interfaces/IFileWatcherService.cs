namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for monitoring file system for new images
/// </summary>
public interface IFileWatcherService
{
    /// <summary>
    /// Starts monitoring a directory for new image files
    /// </summary>
    /// <param name="directoryPath">Path to monitor</param>
    /// <param name="fileExtensions">File extensions to watch</param>
    /// <param name="onNewFile">Callback when new file is detected</param>
    Task StartWatchingAsync(string directoryPath, string[] fileExtensions, Func<string, Task> onNewFile);
    
    /// <summary>
    /// Stops monitoring
    /// </summary>
    Task StopWatchingAsync();
    
    /// <summary>
    /// Checks if currently monitoring
    /// </summary>
    /// <returns>True if monitoring</returns>
    bool IsWatching { get; }
    
    /// <summary>
    /// Gets the current watch directory
    /// </summary>
    /// <returns>Current directory being watched</returns>
    string? CurrentWatchDirectory { get; }
}
