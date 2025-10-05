using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Logging;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Service for generating GPT prompts for object detection
/// </summary>
public class PromptService : IPromptService
{
    private readonly ILogger<PromptService> _logger;

    public PromptService(ILogger<PromptService> logger)
    {
        _logger = logger;
    }

    public Task<string> BuildDetectionPromptAsync(DetectionRequest request)
    {
        _logger.LogDebug("Building prompt for detection type: {DetectionType}", request.DetectionType);

        var result = request.DetectionType switch
        {
            DetectionType.ChickenCount => BuildChickenCountPrompt(request),
            DetectionType.ObjectPresence => BuildObjectPresencePrompt(request),
            DetectionType.GeneralDetection => BuildGeneralDetectionPrompt(request),
            DetectionType.Custom => BuildCustomPrompt(request),
            _ => BuildDefaultPrompt(request)
        };
        
        return Task.FromResult(result);
    }

    public string BuildChickenCountPrompt(DetectionRequest request)
    {
        var prompt = $@"Please analyze this image and tell me exactly how many chickens you can find in this picture. 

Please respond in the following JSON format:
{{
    ""chicken_count"": <number>,
    ""confidence"": <0.0 to 1.0>,
    ""locations"": [""description of where each chicken is located""],
    ""notes"": ""any additional observations""
}}

If you cannot see any chickens, respond with chicken_count: 0. Be precise and only count actual chickens, not other birds or objects that might look similar.";

        _logger.LogDebug("Generated chicken count prompt");
        return prompt;
    }

    public string BuildObjectPresencePrompt(DetectionRequest request)
    {
        var objectTypes = string.Join(", ", request.TargetObjects);
        var prompt = $@"Look at this image and tell me if you can find any of these objects: {objectTypes}.

Please respond with ONLY 'YES' or 'NO' - no other text.

If you see any of the specified objects, respond 'YES'.
If you do not see any of the specified objects, respond 'NO'.";

        _logger.LogDebug("Generated object presence prompt for objects: {Objects}", objectTypes);
        return prompt;
    }

    public string BuildGeneralDetectionPrompt(DetectionRequest request)
    {
        var prompt = $@"Please analyze this image and identify all objects you can see. 

Respond in the following JSON format:
{{
    ""objects_found"": [
        {{
            ""object_type"": ""<type>"",
            ""confidence"": <0.0 to 1.0>,
            ""location"": ""<description>"",
            ""count"": <number>
        }}
    ],
    ""total_objects"": <number>,
    ""image_description"": ""<brief description of the scene>""
}}

Focus on clearly visible objects and provide accurate counts.";

        _logger.LogDebug("Generated general detection prompt");
        return prompt;
    }

    public string BuildCustomPrompt(DetectionRequest request)
    {
        var prompt = string.IsNullOrWhiteSpace(request.CustomPrompt) 
            ? BuildDefaultPrompt(request)
            : request.CustomPrompt;

        _logger.LogDebug("Using custom prompt: {CustomPrompt}", prompt);
        return prompt;
    }

    private string BuildDefaultPrompt(DetectionRequest request)
    {
        var prompt = $@"Please analyze this image and tell me what you can see. 

Respond in JSON format with:
{{
    ""objects_detected"": [""list of objects found""],
    ""confidence"": <0.0 to 1.0>,
    ""description"": ""<brief description of the scene>""
}}";

        _logger.LogDebug("Generated default prompt");
        return prompt;
    }
}
