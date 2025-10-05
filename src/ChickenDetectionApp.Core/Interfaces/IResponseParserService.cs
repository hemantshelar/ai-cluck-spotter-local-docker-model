using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Core.Interfaces;

/// <summary>
/// Interface for parsing GPT responses into structured detection results
/// </summary>
public interface IResponseParserService
{
    /// <summary>
    /// Parses a GPT response into a detection result
    /// </summary>
    /// <param name="gptResponse">Raw GPT response</param>
    /// <param name="request">Original detection request</param>
    /// <returns>Parsed detection result</returns>
    Task<DetectionResult> ParseDetectionResponseAsync(string gptResponse, DetectionRequest request);
    
    /// <summary>
    /// Parses a chicken count response
    /// </summary>
    /// <param name="response">GPT response</param>
    /// <returns>Detection result with chicken count</returns>
    DetectionResult ParseChickenCountResponse(string response);
    
    /// <summary>
    /// Parses an object presence response
    /// </summary>
    /// <param name="response">GPT response</param>
    /// <returns>Detection result with object presence</returns>
    DetectionResult ParseObjectPresenceResponse(string response);
    
    /// <summary>
    /// Parses a general detection response
    /// </summary>
    /// <param name="response">GPT response</param>
    /// <returns>Detection result with general objects</returns>
    DetectionResult ParseGeneralDetectionResponse(string response);
    
    /// <summary>
    /// Validates if a response is in the expected format
    /// </summary>
    /// <param name="response">GPT response</param>
    /// <param name="detectionType">Type of detection</param>
    /// <returns>True if valid format</returns>
    bool ValidateResponseFormat(string response, DetectionType detectionType);
}
