using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using ChickenDetectionApp.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Main detection service for GPT-based image detection
/// </summary>
public class DetectionService : IDetectionService
{
    private readonly IGptObjectDetector _gptDetector;
    private readonly IImageProcessor _imageProcessor;
    private readonly ILogger<DetectionService> _logger;

    public DetectionService(
        IGptObjectDetector gptDetector,
        IImageProcessor imageProcessor,
        ILogger<DetectionService> logger)
    {
        _gptDetector = gptDetector;
        _imageProcessor = imageProcessor;
        _logger = logger;
    }

    public async Task<DetectionResult> ProcessImageAsync(string imagePath, DetectionRequest request)
    {
        _logger.LogInformation("Processing image: {ImagePath} with detection type: {DetectionType}", 
            imagePath, request.DetectionType);

        try
        {
            // Validate image
            if (!await CanProcessImageAsync(imagePath))
            {
                return new DetectionResult
                {
                    Success = false,
                    ErrorMessage = $"Image cannot be processed: {imagePath}",
                    ProcessedAt = DateTime.UtcNow
                };
            }

            // Load image data
            var imageData = await _imageProcessor.LoadImageDataAsync(imagePath);
            
            // Process with GPT detector
            var result = await _gptDetector.DetectAsync(imageData, request);
            
            _logger.LogInformation("Detection completed for {ImagePath}. Success: {Success}, Objects: {ObjectCount}", 
                imagePath, result.Success, result.ObjectCount);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing image: {ImagePath}", imagePath);
            return new DetectionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                ProcessedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<List<DetectionResult>> ProcessImagesAsync(List<string> imagePaths, DetectionRequest request)
    {
        _logger.LogInformation("Processing {Count} images in batch", imagePaths.Count);

        var results = new List<DetectionResult>();
        var tasks = imagePaths.Select(imagePath => ProcessImageAsync(imagePath, request));
        
        try
        {
            var batchResults = await Task.WhenAll(tasks);
            results.AddRange(batchResults);
            
            var successCount = results.Count(r => r.Success);
            _logger.LogInformation("Batch processing completed. Success: {SuccessCount}/{TotalCount}", 
                successCount, results.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in batch processing");
            // Add error results for any failed images
            foreach (var imagePath in imagePaths)
            {
                results.Add(new DetectionResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    ProcessedAt = DateTime.UtcNow
                });
            }
        }

        return results;
    }

    public async Task<ProcessingJob> ProcessJobAsync(ProcessingJob job)
    {
        _logger.LogInformation("Processing job: {JobId} for image: {ImagePath}", 
            job.Id, job.ImagePath);

        job.Status = DetectionStatus.Processing;
        job.StartedAt = DateTime.UtcNow;

        try
        {
            var result = await ProcessImageAsync(job.ImagePath, job.Request);
            
            job.Result = result;
            job.Status = result.Success ? DetectionStatus.Completed : DetectionStatus.Failed;
            job.CompletedAt = DateTime.UtcNow;
            job.ProcessingTime = job.CompletedAt.Value - job.StartedAt.Value;

            if (!result.Success)
            {
                job.ErrorMessage = result.ErrorMessage;
            }

            _logger.LogInformation("Job {JobId} completed with status: {Status}", 
                job.Id, job.Status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing job: {JobId}", job.Id);
            
            job.Status = DetectionStatus.Failed;
            job.ErrorMessage = ex.Message;
            job.CompletedAt = DateTime.UtcNow;
            job.ProcessingTime = job.CompletedAt.Value - job.StartedAt.Value;
        }

        return job;
    }

    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            var models = await _gptDetector.GetAvailableModelsAsync();
            return models.Any();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return false;
        }
    }

    public async Task<List<string>> GetAvailableModelsAsync()
    {
        try
        {
            return await _gptDetector.GetAvailableModelsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return new List<string>();
        }
    }

    public async Task<bool> CanProcessImageAsync(string imagePath)
    {
        try
        {
            return await _imageProcessor.ValidateImageAsync(imagePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating image: {ImagePath}", imagePath);
            return false;
        }
    }
}
