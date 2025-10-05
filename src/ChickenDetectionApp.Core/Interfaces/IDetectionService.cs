using ChickenDetectionApp.Core.Entities;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Main interface for the detection service
/// </summary>
public interface IDetectionService
{
    /// <summary>
    /// Processes a single image file
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <param name="request">Detection request parameters</param>
    /// <returns>Detection result</returns>
    Task<DetectionResult> ProcessImageAsync(string imagePath, DetectionRequest request);
    
    /// <summary>
    /// Processes multiple image files in batch
    /// </summary>
    /// <param name="imagePaths">List of image file paths</param>
    /// <param name="request">Detection request parameters</param>
    /// <returns>List of detection results</returns>
    Task<List<DetectionResult>> ProcessImagesAsync(List<string> imagePaths, DetectionRequest request);
    
    /// <summary>
    /// Processes a processing job
    /// </summary>
    /// <param name="job">Processing job</param>
    /// <returns>Updated processing job with result</returns>
    Task<ProcessingJob> ProcessJobAsync(ProcessingJob job);
    
    /// <summary>
    /// Gets the health status of the detection service
    /// </summary>
    /// <returns>True if healthy</returns>
    Task<bool> IsHealthyAsync();
    
    /// <summary>
    /// Gets available models
    /// </summary>
    /// <returns>List of available model names</returns>
    Task<List<string>> GetAvailableModelsAsync();
    
    /// <summary>
    /// Validates if an image file can be processed
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <returns>True if processable</returns>
    Task<bool> CanProcessImageAsync(string imagePath);
}
