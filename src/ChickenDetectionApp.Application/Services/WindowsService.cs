using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Windows Service for monitoring file system and processing images with GPT models
/// </summary>
public class WindowsService : BackgroundService
{
    private readonly IDetectionService _detectionService;
    private readonly IFileWatcherService _fileWatcher;
    private readonly IJobQueue _jobQueue;
    private readonly ILogger<WindowsService> _logger;
    private readonly ServiceConfiguration _configuration;
    private readonly SemaphoreSlim _semaphore;

    public WindowsService(
        IDetectionService detectionService,
        IFileWatcherService fileWatcher,
        IJobQueue jobQueue,
        ILogger<WindowsService> logger,
        IOptions<ServiceConfiguration> configuration)
    {
        _detectionService = detectionService;
        _fileWatcher = fileWatcher;
        _jobQueue = jobQueue;
        _logger = logger;
        _configuration = configuration.Value;
        _semaphore = new SemaphoreSlim(_configuration.MaxConcurrentJobs);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Windows Service starting...");

        try
        {
            // Start file watching if enabled
            if (_configuration.EnableFileWatching)
            {
                await StartFileWatchingAsync(stoppingToken);
            }

            // Start job processing
            await StartJobProcessingAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Windows Service execution");
        }
        finally
        {
            _logger.LogInformation("Windows Service stopping...");
        }
    }

    private async Task StartFileWatchingAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting file watching for directory: {Directory}", _configuration.WatchDirectory);

        await _fileWatcher.StartWatchingAsync(
            _configuration.WatchDirectory,
            _configuration.SupportedExtensions,
            async (imagePath) => await OnNewImageDetectedAsync(imagePath));

        _logger.LogInformation("File watching started successfully");
    }

    private async Task StartJobProcessingAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting job processing...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = await _jobQueue.DequeueJobAsync();
                if (job != null)
                {
                    _ = Task.Run(async () => await ProcessJobAsync(job), stoppingToken);
                }
                else
                {
                    // No jobs available, wait a bit
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in job processing loop");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task OnNewImageDetectedAsync(string imagePath)
    {
        _logger.LogInformation("New image detected: {ImagePath}", imagePath);

        try
        {
            // Create detection request
            var request = new DetectionRequest
            {
                ImagePath = imagePath,
                DetectionType = DetectionType.ChickenCount,
                ConfidenceThreshold = 0.7,
                RequireStructuredResponse = true,
                CorrelationId = Guid.NewGuid().ToString()
            };

            // Create processing job
            var job = new ProcessingJob
            {
                ImagePath = imagePath,
                Request = request,
                Status = DetectionStatus.Pending,
                MaxRetries = _configuration.MaxRetries,
                CorrelationId = request.CorrelationId
            };

            // Add to queue
            await _jobQueue.EnqueueJobAsync(job);
            
            _logger.LogInformation("Job created for image: {ImagePath}, JobId: {JobId}", 
                imagePath, job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating job for image: {ImagePath}", imagePath);
        }
    }

    private async Task ProcessJobAsync(ProcessingJob job)
    {
        await _semaphore.WaitAsync();
        
        try
        {
            _logger.LogInformation("Processing job: {JobId} for image: {ImagePath}", 
                job.Id, job.ImagePath);

            // Process the job
            var result = await _detectionService.ProcessJobAsync(job);

            // Save result if needed
            if (result.Result?.Success == true)
            {
                await SaveDetectionResultAsync(result);
            }

            _logger.LogInformation("Job {JobId} completed with status: {Status}", 
                result.Id, result.Status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing job: {JobId}", job.Id);
            
            // Update job with error
            job.Status = DetectionStatus.Failed;
            job.ErrorMessage = ex.Message;
            job.CompletedAt = DateTime.UtcNow;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task SaveDetectionResultAsync(ProcessingJob job)
    {
        try
        {
            if (job.Result == null) return;

            var outputPath = Path.Combine(_configuration.OutputDirectory, 
                $"{Path.GetFileNameWithoutExtension(job.ImagePath)}_result.json");

            var resultData = new
            {
                JobId = job.Id,
                ImagePath = job.ImagePath,
                ProcessedAt = job.CompletedAt ?? DateTime.UtcNow,
                Status = job.Status.ToString(),
                Result = job.Result,
                ProcessingTime = job.ProcessingTime
            };

            var json = System.Text.Json.JsonSerializer.Serialize(resultData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(outputPath, json);
            
            _logger.LogInformation("Detection result saved to: {OutputPath}", outputPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving detection result for job: {JobId}", job.Id);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping Windows Service...");

        if (_fileWatcher.IsWatching)
        {
            await _fileWatcher.StopWatchingAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
