using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ChickenDetectionApp.Infrastructure.Docker;

/// <summary>
/// Client for communicating with Docker-hosted GPT models
/// </summary>
public class DockerModelClient : IDockerModelClient
{
    private readonly ILogger<DockerModelClient> _logger;
    private readonly DockerModelOptions _options;

    public DockerModelClient(
        ILogger<DockerModelClient> logger,
        IOptions<DockerModelOptions> options)
    {
        _logger = logger;
        _options = options.Value;
    }

    public async Task<string> SendRequestAsync(DockerModelInfo model, string prompt, string base64Image)
    {
        _logger.LogDebug("Sending request to Docker model: {ModelName}", model.Name);

        try
        {
            // Mock implementation - simulate processing time
            await Task.Delay(1000);

            // Mock response based on prompt type
            var response = GenerateMockResponse(prompt);
            
            _logger.LogDebug("Received response from model: {ModelName}", model.Name);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending request to Docker model: {ModelName}", model.Name);
            throw;
        }
    }

    public async Task<ModelStatus> GetModelStatusAsync(string modelName)
    {
        try
        {
            var models = await GetAvailableModelsAsync();
            var model = models.FirstOrDefault(m => m.Name == modelName);
            
            if (model == null)
            {
                return ModelStatus.Unknown;
            }

            // Mock implementation - assume all configured models are available
            return ModelStatus.Available;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking model status: {ModelName}", modelName);
            return ModelStatus.Error;
        }
    }

    public async Task<List<DockerModelInfo>> GetAvailableModelsAsync()
    {
        try
        {
            var models = new List<DockerModelInfo>();
            
            // Get models from configuration
            foreach (var modelConfig in _options.AvailableModels)
            {
                var model = new DockerModelInfo
                {
                    Name = modelConfig.Name,
                    Id = modelConfig.Id,
                    ContainerId = modelConfig.Id, // Assuming container ID matches model ID
                    Parameters = modelConfig.Parameters,
                    Size = modelConfig.Size,
                    IsDefault = modelConfig.IsDefault,
                    DockerEndpoint = _options.DockerEndpoint,
                    RequestTimeout = _options.RequestTimeout,
                    MaxRetries = _options.MaxRetries
                };

                // Check if model is available
                model.IsAvailable = await IsModelHealthyAsync(model);
                model.Status = model.IsAvailable ? "Available" : "Unavailable";
                model.LastHealthCheck = DateTime.UtcNow;

                models.Add(model);
            }

            return models;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return new List<DockerModelInfo>();
        }
    }

    public async Task<bool> IsDockerAvailableAsync()
    {
        try
        {
            // Mock implementation - assume Docker is available
            await Task.Delay(100);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Docker is not available");
            return false;
        }
    }

    public async Task<Dictionary<string, bool>> GetModelsHealthAsync()
    {
        var healthStatus = new Dictionary<string, bool>();
        
        try
        {
            var models = await GetAvailableModelsAsync();
            
            foreach (var model in models)
            {
                healthStatus[model.Name] = await IsModelHealthyAsync(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking models health");
        }

        return healthStatus;
    }

    private string GenerateMockResponse(string prompt)
    {
        // Generate mock responses based on prompt content
        if (prompt.Contains("chicken") && prompt.Contains("count"))
        {
            return @"{
                ""chicken_count"": 3,
                ""confidence"": 0.85,
                ""locations"": [""left side of image"", ""center background"", ""right foreground""],
                ""notes"": ""Three chickens visible in the image""
            }";
        }
        else if (prompt.Contains("YES") || prompt.Contains("NO"))
        {
            return "YES";
        }
        else if (prompt.Contains("objects_found"))
        {
            return @"{
                ""objects_found"": [
                    {
                        ""object_type"": ""chicken"",
                        ""confidence"": 0.9,
                        ""location"": ""left side"",
                        ""count"": 2
                    },
                    {
                        ""object_type"": ""fence"",
                        ""confidence"": 0.8,
                        ""location"": ""background"",
                        ""count"": 1
                    }
                ],
                ""total_objects"": 3,
                ""image_description"": ""Farm scene with chickens and a fence""
            }";
        }
        else
        {
            return @"{
                ""objects_detected"": [""chicken"", ""fence"", ""grass""],
                ""confidence"": 0.8,
                ""description"": ""Farm scene with various objects""
            }";
        }
    }

    private async Task<bool> IsModelHealthyAsync(DockerModelInfo model)
    {
        try
        {
            // Mock implementation - assume all models are healthy
            await Task.Delay(50);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Model health check failed for: {ModelName}", model.Name);
            return false;
        }
    }

    public void Dispose()
    {
        // Mock implementation - nothing to dispose
    }
}

/// <summary>
/// Configuration options for Docker models
/// </summary>
public class DockerModelOptions
{
    public string DockerEndpoint { get; set; } = "npipe://./pipe/docker_engine";
    public string DefaultModel { get; set; } = string.Empty;
    public List<DockerModelConfig> AvailableModels { get; set; } = new();
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxRetries { get; set; } = 3;
}

/// <summary>
/// Docker model configuration
/// </summary>
public class DockerModelConfig
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
