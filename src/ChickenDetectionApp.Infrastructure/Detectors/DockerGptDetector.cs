using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using ChickenDetectionApp.Infrastructure.Docker;
using Microsoft.Extensions.Logging;

namespace ChickenDetectionApp.Infrastructure.Detectors;

/// <summary>
/// GPT-based object detector using Docker models
/// </summary>
public class DockerGptDetector : IGptObjectDetector
{
    private readonly IDockerModelClient _dockerClient;
    private readonly IImageProcessor _imageProcessor;
    private readonly IPromptService _promptService;
    private readonly IResponseParserService _responseParser;
    private readonly IModelSelector _modelSelector;
    private readonly ILogger<DockerGptDetector> _logger;

    public DockerGptDetector(
        IDockerModelClient dockerClient,
        IImageProcessor imageProcessor,
        IPromptService promptService,
        IResponseParserService responseParser,
        IModelSelector modelSelector,
        ILogger<DockerGptDetector> logger)
    {
        _dockerClient = dockerClient;
        _imageProcessor = imageProcessor;
        _promptService = promptService;
        _responseParser = responseParser;
        _modelSelector = modelSelector;
        _logger = logger;
    }

    public async Task<DetectionResult> DetectAsync(byte[] imageData, DetectionRequest request)
    {
        _logger.LogInformation("Starting GPT detection for image data with detection type: {DetectionType}", 
            request.DetectionType);

        var startTime = DateTime.UtcNow;

        try
        {
            // Select appropriate model
            var model = await _modelSelector.SelectModelAsync(request);
            _logger.LogDebug("Selected model: {ModelName}", model.Name);

            // Generate prompt
            var prompt = await _promptService.BuildDetectionPromptAsync(request);
            _logger.LogDebug("Generated prompt for detection type: {DetectionType}", request.DetectionType);

            // Convert image to base64
            var base64Image = _imageProcessor.ConvertToBase64(imageData);
            _logger.LogDebug("Converted image to base64, size: {Size} characters", base64Image.Length);

            // Send request to Docker model
            var gptResponse = await _dockerClient.SendRequestAsync(model, prompt, base64Image);
            _logger.LogDebug("Received response from GPT model, length: {Length} characters", gptResponse.Length);

            // Parse response
            var result = await _responseParser.ParseDetectionResponseAsync(gptResponse, request);
            
            // Add metadata
            result.ModelUsed = model.Name;
            result.PromptUsed = prompt;
            result.RawGptResponse = gptResponse;
            result.ProcessingTime = DateTime.UtcNow - startTime;

            _logger.LogInformation("GPT detection completed. Success: {Success}, Objects: {ObjectCount}, Confidence: {Confidence}", 
                result.Success, result.ObjectCount, result.Confidence);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during GPT detection");
            
            return new DetectionResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                ProcessedAt = DateTime.UtcNow,
                ProcessingTime = DateTime.UtcNow - startTime
            };
        }
    }

    public async Task<DetectionResult> DetectAsync(string imagePath, DetectionRequest request)
    {
        _logger.LogInformation("Starting GPT detection for image: {ImagePath}", imagePath);

        try
        {
            // Validate image
            if (!await _imageProcessor.ValidateImageAsync(imagePath))
            {
                return new DetectionResult
                {
                    Success = false,
                    ErrorMessage = $"Invalid image file: {imagePath}",
                    ProcessedAt = DateTime.UtcNow
                };
            }

            // Load image data
            var imageData = await _imageProcessor.LoadImageDataAsync(imagePath);
            _logger.LogDebug("Loaded image data, size: {Size} bytes", imageData.Length);

            // Update request with image path
            request.ImagePath = imagePath;

            // Process with image data
            return await DetectAsync(imageData, request);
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

    public async Task<List<string>> GetAvailableModelsAsync()
    {
        try
        {
            var models = await _dockerClient.GetAvailableModelsAsync();
            return models.Where(m => m.IsAvailable).Select(m => m.Name).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available models");
            return new List<string>();
        }
    }

    public async Task<bool> IsModelAvailableAsync(string modelName)
    {
        try
        {
            var models = await _dockerClient.GetAvailableModelsAsync();
            return models.Any(m => m.Name == modelName && m.IsAvailable);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking model availability: {ModelName}", modelName);
            return false;
        }
    }
}
