using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.ValueObjects;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Interface for configuration management
/// </summary>
public interface IConfigurationService
{
    DetectionConfiguration GetDetectionConfiguration();
    ServiceConfiguration GetServiceConfiguration();
    string GetDefaultModel();
    double GetConfidenceThreshold();
    string[] GetSupportedFormats();
    TimeSpan GetRequestTimeout();
    int GetMaxRetries();
    bool IsLoggingEnabled();
    string GetLogLevel();
    bool RequireStructuredResponse();
    string GetWatchDirectory();
    string[] GetSupportedExtensions();
    string GetOutputDirectory();
    bool IsFileWatchingEnabled();
    bool IsBatchProcessingEnabled();
    int GetBatchSize();
    TimeSpan GetBatchInterval();
    int GetMaxConcurrentJobs();
    TimeSpan GetJobTimeout();
    bool IsRetryEnabled();
    int GetServiceMaxRetries();
    TimeSpan GetRetryDelay();
}
