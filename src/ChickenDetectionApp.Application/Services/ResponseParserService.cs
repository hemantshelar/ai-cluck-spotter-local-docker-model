using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Service for parsing GPT responses into structured detection results
/// </summary>
public class ResponseParserService : IResponseParserService
{
    private readonly ILogger<ResponseParserService> _logger;

    public ResponseParserService(ILogger<ResponseParserService> logger)
    {
        _logger = logger;
    }

    public Task<DetectionResult> ParseDetectionResponseAsync(string gptResponse, DetectionRequest request)
    {
        _logger.LogDebug("Parsing GPT response for detection type: {DetectionType}", request.DetectionType);

        try
        {
            var result = request.DetectionType switch
            {
                DetectionType.ChickenCount => ParseChickenCountResponse(gptResponse),
                DetectionType.ObjectPresence => ParseObjectPresenceResponse(gptResponse),
                DetectionType.GeneralDetection => ParseGeneralDetectionResponse(gptResponse),
                _ => ParseDefaultResponse(gptResponse)
            };
            return Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse GPT response: {Response}", gptResponse);
            return Task.FromResult(CreateErrorResult("Failed to parse detection response"));
        }
    }

    public DetectionResult ParseChickenCountResponse(string response)
    {
        _logger.LogDebug("Parsing chicken count response");

        // Try to extract JSON from response
        var jsonMatch = Regex.Match(response, @"\{.*\}", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            try
            {
                var jsonResponse = JsonSerializer.Deserialize<ChickenCountResponse>(jsonMatch.Value);
                if (jsonResponse != null)
                {
                    return new DetectionResult
                    {
                        Success = true,
                        ObjectCount = jsonResponse.ChickenCount,
                        Confidence = jsonResponse.Confidence,
                        DetectedObjects = new List<DetectedObject>
                        {
                            new DetectedObject
                            {
                                ObjectType = "chicken",
                                Count = jsonResponse.ChickenCount,
                                Confidence = jsonResponse.Confidence,
                                Locations = jsonResponse.Locations,
                                Notes = jsonResponse.Notes
                            }
                        },
                        ProcessedAt = DateTime.UtcNow
                    };
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse JSON response, trying text parsing");
            }
        }

        // Fallback: try to extract number from text
        var numberMatch = Regex.Match(response, @"(\d+)\s*chicken", RegexOptions.IgnoreCase);
        if (numberMatch.Success)
        {
            var count = int.Parse(numberMatch.Groups[1].Value);
            return new DetectionResult
            {
                Success = true,
                ObjectCount = count,
                Confidence = 0.8, // Default confidence for text parsing
                DetectedObjects = new List<DetectedObject>
                {
                    new DetectedObject
                    {
                        ObjectType = "chicken",
                        Count = count,
                        Confidence = 0.8
                    }
                },
                ProcessedAt = DateTime.UtcNow
            };
        }

        return CreateErrorResult("Could not parse chicken count from response");
    }

    public DetectionResult ParseObjectPresenceResponse(string response)
    {
        _logger.LogDebug("Parsing object presence response");

        var cleanResponse = response.Trim().ToUpper();
        var isPresent = cleanResponse == "YES";
        
        return new DetectionResult
        {
            Success = true,
            ObjectCount = isPresent ? 1 : 0,
            Confidence = isPresent ? 0.9 : 0.8,
            DetectedObjects = new List<DetectedObject>
            {
                new DetectedObject
                {
                    ObjectType = "requested_object",
                    Count = isPresent ? 1 : 0,
                    Confidence = isPresent ? 0.9 : 0.8,
                    IsPresent = isPresent
                }
            },
            ProcessedAt = DateTime.UtcNow
        };
    }

    public DetectionResult ParseGeneralDetectionResponse(string response)
    {
        _logger.LogDebug("Parsing general detection response");

        var jsonMatch = Regex.Match(response, @"\{.*\}", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            try
            {
                var jsonResponse = JsonSerializer.Deserialize<GeneralDetectionResponse>(jsonMatch.Value);
                if (jsonResponse != null)
                {
                    return new DetectionResult
                    {
                        Success = true,
                        ObjectCount = jsonResponse.TotalObjects,
                        Confidence = CalculateAverageConfidence(jsonResponse.ObjectsFound),
                        DetectedObjects = jsonResponse.ObjectsFound.Select(obj => new DetectedObject
                        {
                            ObjectType = obj.ObjectType,
                            Count = obj.Count,
                            Confidence = obj.Confidence,
                            Location = obj.Location
                        }).ToList(),
                        ImageDescription = jsonResponse.ImageDescription,
                        ProcessedAt = DateTime.UtcNow
                    };
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse JSON response for general detection");
            }
        }

        return CreateErrorResult("Could not parse general detection response");
    }

    public bool ValidateResponseFormat(string response, DetectionType detectionType)
    {
        return detectionType switch
        {
            DetectionType.ChickenCount => ValidateChickenCountResponse(response),
            DetectionType.ObjectPresence => ValidateObjectPresenceResponse(response),
            DetectionType.GeneralDetection => ValidateGeneralDetectionResponse(response),
            _ => !string.IsNullOrWhiteSpace(response)
        };
    }

    private DetectionResult ParseDefaultResponse(string response)
    {
        _logger.LogDebug("Parsing default response");

        var jsonMatch = Regex.Match(response, @"\{.*\}", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            try
            {
                var jsonResponse = JsonSerializer.Deserialize<DefaultDetectionResponse>(jsonMatch.Value);
                if (jsonResponse != null)
                {
                    return new DetectionResult
                    {
                        Success = true,
                        ObjectCount = jsonResponse.ObjectsDetected?.Count ?? 0,
                        Confidence = jsonResponse.Confidence,
                        ImageDescription = jsonResponse.Description,
                        ProcessedAt = DateTime.UtcNow
                    };
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse JSON response for default detection");
            }
        }

        return CreateErrorResult("Could not parse default response");
    }

    private bool ValidateChickenCountResponse(string response)
    {
        return response.Contains("chicken_count") || Regex.IsMatch(response, @"\d+\s*chicken", RegexOptions.IgnoreCase);
    }

    private bool ValidateObjectPresenceResponse(string response)
    {
        var cleanResponse = response.Trim().ToUpper();
        return cleanResponse == "YES" || cleanResponse == "NO";
    }

    private bool ValidateGeneralDetectionResponse(string response)
    {
        return response.Contains("objects_found") || response.Contains("total_objects");
    }

    private double CalculateAverageConfidence(List<ObjectDetection> objects)
    {
        if (!objects.Any()) return 0.0;
        return objects.Average(obj => obj.Confidence);
    }

    private DetectionResult CreateErrorResult(string errorMessage)
    {
        return new DetectionResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ObjectCount = 0,
            Confidence = 0.0,
            ProcessedAt = DateTime.UtcNow
        };
    }
}

// Response models for JSON deserialization
public class ChickenCountResponse
{
    public int ChickenCount { get; set; }
    public double Confidence { get; set; }
    public List<string> Locations { get; set; } = new();
    public string Notes { get; set; } = string.Empty;
}

public class GeneralDetectionResponse
{
    public List<ObjectDetection> ObjectsFound { get; set; } = new();
    public int TotalObjects { get; set; }
    public string ImageDescription { get; set; } = string.Empty;
}

public class ObjectDetection
{
    public string ObjectType { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DefaultDetectionResponse
{
    public List<string>? ObjectsDetected { get; set; }
    public double Confidence { get; set; }
    public string Description { get; set; } = string.Empty;
}
