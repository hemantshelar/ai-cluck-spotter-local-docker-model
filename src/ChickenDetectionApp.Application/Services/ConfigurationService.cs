using ChickenDetectionApp.Core.Entities;
using ChickenDetectionApp.Core.Interfaces;
using ChickenDetectionApp.Core.ValueObjects;
using Microsoft.Extensions.Options;

namespace ChickenDetectionApp.Application.Services;

/// <summary>
/// Service for managing application configuration
/// </summary>
public class ConfigurationService : IConfigurationService
{
    private readonly IOptions<DetectionConfiguration> _detectionOptions;
    private readonly IOptions<ServiceConfiguration> _serviceOptions;

    public ConfigurationService(
        IOptions<DetectionConfiguration> detectionOptions,
        IOptions<ServiceConfiguration> serviceOptions)
    {
        _detectionOptions = detectionOptions;
        _serviceOptions = serviceOptions;
    }

    public DetectionConfiguration GetDetectionConfiguration()
    {
        return _detectionOptions.Value;
    }

    public ServiceConfiguration GetServiceConfiguration()
    {
        return _serviceOptions.Value;
    }

    public string GetDefaultModel()
    {
        return _detectionOptions.Value.DefaultModel;
    }

    public double GetConfidenceThreshold()
    {
        return _detectionOptions.Value.ConfidenceThreshold;
    }

    public string[] GetSupportedFormats()
    {
        return _detectionOptions.Value.SupportedFormats;
    }

    public TimeSpan GetRequestTimeout()
    {
        return _detectionOptions.Value.RequestTimeout;
    }

    public int GetMaxRetries()
    {
        return _detectionOptions.Value.MaxRetries;
    }

    public bool IsLoggingEnabled()
    {
        return _detectionOptions.Value.EnableLogging;
    }

    public string GetLogLevel()
    {
        return _detectionOptions.Value.LogLevel;
    }

    public bool RequireStructuredResponse()
    {
        return _detectionOptions.Value.RequireStructuredResponse;
    }

    public string GetWatchDirectory()
    {
        return _serviceOptions.Value.WatchDirectory;
    }

    public string[] GetSupportedExtensions()
    {
        return _serviceOptions.Value.SupportedExtensions;
    }

    public string GetOutputDirectory()
    {
        return _serviceOptions.Value.OutputDirectory;
    }

    public bool IsFileWatchingEnabled()
    {
        return _serviceOptions.Value.EnableFileWatching;
    }

    public bool IsBatchProcessingEnabled()
    {
        return _serviceOptions.Value.EnableBatchProcessing;
    }

    public int GetBatchSize()
    {
        return _serviceOptions.Value.BatchSize;
    }

    public TimeSpan GetBatchInterval()
    {
        return _serviceOptions.Value.BatchInterval;
    }

    public int GetMaxConcurrentJobs()
    {
        return _serviceOptions.Value.MaxConcurrentJobs;
    }

    public TimeSpan GetJobTimeout()
    {
        return _serviceOptions.Value.JobTimeout;
    }

    public bool IsRetryEnabled()
    {
        return _serviceOptions.Value.EnableRetry;
    }

    public int GetServiceMaxRetries()
    {
        return _serviceOptions.Value.MaxRetries;
    }

    public TimeSpan GetRetryDelay()
    {
        return _serviceOptions.Value.RetryDelay;
    }
}
