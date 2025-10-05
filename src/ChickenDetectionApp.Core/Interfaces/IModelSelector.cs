using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for selecting appropriate GPT models for detection
/// </summary>
public interface IModelSelector
{
    /// <summary>
    /// Selects the best model for a detection request
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>Selected Docker model</returns>
    Task<DockerModelInfo> SelectModelAsync(DetectionRequest request);
    
    /// <summary>
    /// Gets the default model for detection
    /// </summary>
    /// <returns>Default model</returns>
    Task<DockerModelInfo> GetDefaultModelAsync();
    
    /// <summary>
    /// Gets all available models
    /// </summary>
    /// <returns>List of available models</returns>
    Task<List<DockerModelInfo>> GetAvailableModelsAsync();
    
    /// <summary>
    /// Checks if a specific model is available
    /// </summary>
    /// <param name="modelName">Name of the model</param>
    /// <returns>True if available</returns>
    Task<bool> IsModelAvailableAsync(string modelName);
}
