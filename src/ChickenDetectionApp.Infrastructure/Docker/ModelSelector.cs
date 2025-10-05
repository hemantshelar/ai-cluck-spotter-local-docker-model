using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChickenDetectionApp.Infrastructure.Docker;

/// <summary>
/// Service for selecting appropriate GPT models for detection
/// </summary>
public class ModelSelector : IModelSelector
{
    private readonly IDockerModelClient _dockerClient;
    private readonly ILogger<ModelSelector> _logger;
    private readonly DockerModelOptions _options;

    public ModelSelector(
        IDockerModelClient dockerClient,
        ILogger<ModelSelector> logger,
        IOptions<DockerModelOptions> options)
    {
        _dockerClient = dockerClient;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<DockerModelInfo> SelectModelAsync(DetectionRequest request)
    {
        _logger.LogDebug("Selecting model for detection request");

        try
        {
            // Strategy 1: Use specific model if requested
            if (!string.IsNullOrEmpty(request.PreferredModel))
            {
                var preferredModel = await GetModelByNameAsync(request.PreferredModel);
                if (preferredModel != null && preferredModel.IsAvailable)
                {
                    _logger.LogDebug("Using preferred model: {ModelName}", preferredModel.Name);
                    return preferredModel;
                }
                else
                {
                    _logger.LogWarning("Preferred model {ModelName} is not available, falling back to default", 
                        request.PreferredModel);
                }
            }

            // Strategy 2: Use default model from configuration
            var defaultModel = await GetDefaultModelAsync();
            if (defaultModel != null && defaultModel.IsAvailable)
            {
                _logger.LogDebug("Using default model: {ModelName}", defaultModel.Name);
                return defaultModel;
            }

            // Strategy 3: Use first available model
            var availableModels = await GetAvailableModelsAsync();
            var firstAvailable = availableModels.FirstOrDefault(m => m.IsAvailable);
            
            if (firstAvailable != null)
            {
                _logger.LogDebug("Using first available model: {ModelName}", firstAvailable.Name);
                return firstAvailable;
            }

            // No models available
            throw new InvalidOperationException("No Docker models are available for detection");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error selecting model");
            throw;
        }
    }

    public async Task<DockerModelInfo> GetDefaultModelAsync()
    {
        try
        {
            var models = await _dockerClient.GetAvailableModelsAsync();
            return models.FirstOrDefault(m => m.IsDefault && m.IsAvailable) 
                   ?? models.FirstOrDefault(m => m.IsAvailable);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting default model");
            return null;
        }
    }

    public async Task<List<DockerModelInfo>> GetAvailableModelsAsync()
    {
        try
        {
            return await _dockerClient.GetAvailableModelsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return new List<DockerModelInfo>();
        }
    }

    public async Task<bool> IsModelAvailableAsync(string modelName)
    {
        try
        {
            var model = await GetModelByNameAsync(modelName);
            return model?.IsAvailable ?? false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking model availability: {ModelName}", modelName);
            return false;
        }
    }

    private async Task<DockerModelInfo> GetModelByNameAsync(string modelName)
    {
        try
        {
            var models = await _dockerClient.GetAvailableModelsAsync();
            return models.FirstOrDefault(m => m.Name == modelName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting model by name: {ModelName}", modelName);
            return null;
        }
    }
}
