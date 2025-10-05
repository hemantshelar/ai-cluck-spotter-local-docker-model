using ChickenDetectionApp.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.IO;

namespace ChickenDetectionApp.Infrastructure.FileWatcher;

/// <summary>
/// File system watcher service for monitoring image files
/// </summary>
public class FileWatcherService : IFileWatcherService, IDisposable
{
    private readonly ILogger<FileWatcherService> _logger;
    private FileSystemWatcher? _fileWatcher;
    private bool _disposed = false;

    public bool IsWatching => _fileWatcher?.EnableRaisingEvents ?? false;
    public string? CurrentWatchDirectory { get; private set; }

    public FileWatcherService(ILogger<FileWatcherService> logger)
    {
        _logger = logger;
    }

    public async Task StartWatchingAsync(string directoryPath, string[] fileExtensions, Func<string, Task> onNewFile)
    {
        _logger.LogInformation("Starting file watching for directory: {Directory}", directoryPath);

        try
        {
            // Validate directory exists
            if (!Directory.Exists(directoryPath))
            {
                _logger.LogWarning("Directory does not exist, creating: {Directory}", directoryPath);
                Directory.CreateDirectory(directoryPath);
            }

            // Stop existing watcher if running
            await StopWatchingAsync();

            // Create new file watcher
            _fileWatcher = new FileSystemWatcher(directoryPath)
            {
                Filter = "*.*",
                IncludeSubdirectories = false,
                EnableRaisingEvents = true
            };

            // Set up event handlers
            _fileWatcher.Created += async (sender, e) => await HandleFileEvent(e, onNewFile, fileExtensions);
            _fileWatcher.Changed += async (sender, e) => await HandleFileEvent(e, onNewFile, fileExtensions);
            _fileWatcher.Error += OnError;

            CurrentWatchDirectory = directoryPath;
            
            _logger.LogInformation("File watching started successfully for directory: {Directory}", directoryPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting file watching for directory: {Directory}", directoryPath);
            throw;
        }
    }

    public async Task StopWatchingAsync()
    {
        _logger.LogInformation("Stopping file watching");

        try
        {
            if (_fileWatcher != null)
            {
                _fileWatcher.EnableRaisingEvents = false;
                _fileWatcher.Dispose();
                _fileWatcher = null;
            }

            CurrentWatchDirectory = null;
            _logger.LogInformation("File watching stopped successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping file watching");
        }

        await Task.CompletedTask;
    }

    private async Task HandleFileEvent(FileSystemEventArgs e, Func<string, Task> onNewFile, string[] fileExtensions)
    {
        try
        {
            var filePath = e.FullPath;
            var fileName = Path.GetFileName(filePath);
            var fileExtension = Path.GetExtension(filePath).ToLowerInvariant();

            _logger.LogDebug("File event detected: {EventType} for file: {FileName}", e.ChangeType, fileName);

            // Check if file extension is supported
            if (!fileExtensions.Contains(fileExtension))
            {
                _logger.LogDebug("Ignoring file with unsupported extension: {Extension}", fileExtension);
                return;
            }

            // Wait a bit for file to be fully written (in case of large files)
            await Task.Delay(1000);

            // Check if file still exists and is accessible
            if (!File.Exists(filePath))
            {
                _logger.LogDebug("File no longer exists, ignoring: {FileName}", fileName);
                return;
            }

            // Check if file is not locked (being written to)
            if (IsFileLocked(filePath))
            {
                _logger.LogDebug("File is locked, will retry later: {FileName}", fileName);
                return;
            }

            _logger.LogInformation("Processing new file: {FileName}", fileName);
            await onNewFile(filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling file event for: {FilePath}", e.FullPath);
        }
    }

    private void OnError(object sender, ErrorEventArgs e)
    {
        _logger.LogError(e.GetException(), "File watcher error occurred");
    }

    private static bool IsFileLocked(string filePath)
    {
        try
        {
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            StopWatchingAsync().Wait();
            _disposed = true;
        }
    }
}
