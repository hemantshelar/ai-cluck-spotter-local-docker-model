using ChickenDetectionApp.Core.Entities;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for GPT-based object detection using Docker models
/// </summary>
public interface IGptObjectDetector
{
    /// <summary>
    /// Detects objects in an image using GPT models
    /// </summary>
    /// <param name="imageData">Image data as byte array</param>
    /// <param name="request">Detection request parameters</param>
    /// <returns>Detection result</returns>
    Task<DetectionResult> DetectAsync(byte[] imageData, DetectionRequest request);
    
    /// <summary>
    /// Detects objects in an image from file path
    /// </summary>
    /// <param name="imagePath">Path to the image file</param>
    /// <param name="request">Detection request parameters</param>
    /// <returns>Detection result</returns>
    Task<DetectionResult> DetectAsync(string imagePath, DetectionRequest request);
    
    /// <summary>
    /// Gets the available GPT models
    /// </summary>
    /// <returns>List of available models</returns>
    Task<List<string>> GetAvailableModelsAsync();
    
    /// <summary>
    /// Checks if a specific model is available
    /// </summary>
    /// <param name="modelName">Name of the model to check</param>
    /// <returns>True if available, false otherwise</returns>
    Task<bool> IsModelAvailableAsync(string modelName);
}
