using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for communicating with Docker-hosted GPT models
/// </summary>
public interface IDockerModelClient
{
    /// <summary>
    /// Sends a request to a Docker-hosted GPT model
    /// </summary>
    /// <param name="model">Docker model information</param>
    /// <param name="prompt">GPT prompt</param>
    /// <param name="base64Image">Base64 encoded image</param>
    /// <returns>GPT response</returns>
    Task<string> SendRequestAsync(DockerModelInfo model, string prompt, string base64Image);
    
    /// <summary>
    /// Gets the status of a Docker model
    /// </summary>
    /// <param name="modelName">Name of the model</param>
    /// <returns>Model status</returns>
    Task<ModelStatus> GetModelStatusAsync(string modelName);
    
    /// <summary>
    /// Lists all available Docker models
    /// </summary>
    /// <returns>List of available models</returns>
    Task<List<DockerModelInfo>> GetAvailableModelsAsync();
    
    /// <summary>
    /// Checks if Docker is running and accessible
    /// </summary>
    /// <returns>True if Docker is accessible</returns>
    Task<bool> IsDockerAvailableAsync();
    
    /// <summary>
    /// Gets the health status of all models
    /// </summary>
    /// <returns>Dictionary of model names and their health status</returns>
    Task<Dictionary<string, bool>> GetModelsHealthAsync();
}
