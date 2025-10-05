using ChickenDetectionApp.Core.Entities;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for generating GPT prompts for object detection
/// </summary>
public interface IPromptService
{
    /// <summary>
    /// Builds a detection prompt based on the request type
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>Formatted prompt for GPT model</returns>
    Task<string> BuildDetectionPromptAsync(DetectionRequest request);
    
    /// <summary>
    /// Builds a chicken count prompt
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>Chicken count prompt</returns>
    string BuildChickenCountPrompt(DetectionRequest request);
    
    /// <summary>
    /// Builds an object presence prompt
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>Object presence prompt</returns>
    string BuildObjectPresencePrompt(DetectionRequest request);
    
    /// <summary>
    /// Builds a general detection prompt
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>General detection prompt</returns>
    string BuildGeneralDetectionPrompt(DetectionRequest request);
    
    /// <summary>
    /// Builds a custom prompt
    /// </summary>
    /// <param name="request">Detection request</param>
    /// <returns>Custom prompt</returns>
    string BuildCustomPrompt(DetectionRequest request);
}
