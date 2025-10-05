# .NET 8 Chicken Detection Application - Detailed Architecture Plan

## 1. Project Structure & Clean Architecture

### Solution Structure

```
ChickenDetectionApp/
├── src/
│   ├── ChickenDetectionApp.Core/           # Domain layer
│   ├── ChickenDetectionApp.Infrastructure/ # Infrastructure layer
│   ├── ChickenDetectionApp.Application/   # Application layer
│   ├── ChickenDetectionApp.Api/          # API layer
│   └── ChickenDetectionApp.Service/       # Windows Service host
├── tests/
│   ├── ChickenDetectionApp.UnitTests/
│   └── ChickenDetectionApp.IntegrationTests/
└── docs/
```

## 2. Core Domain Layer (`ChickenDetectionApp.Core`)

### Entities & Value Objects

- `DetectionResult` - Contains detection confidence, bounding boxes, object types
- `ImageMetadata` - Image properties (dimensions, format, etc.)
- `DetectionRequest` - Input parameters for detection
- `DetectionConfiguration` - Model parameters, thresholds

### Interfaces (Contracts)

- `IImageProcessor` - Image preprocessing/loading
- `IObjectDetector` - Core detection logic
- `IDetectionResultProcessor` - Post-processing results
- `IModelLoader` - Model loading and management
- `IDockerModelClient` - Docker model communication
- `IModelSelector` - Model selection strategy

## 3. Application Layer (`ChickenDetectionApp.Application`)

### Services

- `DetectionService` - Orchestrates the detection pipeline
- `ConfigurationService` - Manages detection parameters
- `ResultValidationService` - Validates detection results
- `PromptService` - Manages GPT prompts for object detection
- `ResponseParserService` - Parses GPT responses into structured data

### Interfaces

- `IDetectionService`
- `IConfigurationService`
- `IResultValidationService`
- `IPromptService`
- `IResponseParserService`

### DTOs

- `DetectionRequestDto`
- `DetectionResponseDto`
- `ConfigurationDto`
- `PromptTemplateDto`
- `ParsedDetectionResultDto`

## 4. Infrastructure Layer (`ChickenDetectionApp.Infrastructure`)

### AI/ML Implementations

- `DockerGptDetector`` - Docker-hosted GPT model implementation
- `OnnxObjectDetector` - ONNX Runtime implementation
- `TensorFlowObjectDetector` - TensorFlow.NET implementation
- `YoloObjectDetector` - YOLO-specific implementation

### Docker Model Integration

- `DockerModelClient` - Docker API client for model communication
- `ModelRegistry` - Registry for available Docker models
- `ModelSelector` - Dynamic model selection based on configuration
- `DockerModelHealthChecker` - Health monitoring for Docker models

### Image Processing

- `OpenCvImageProcessor` - OpenCV.NET implementation
- `SkiaImageProcessor` - SkiaSharp implementation
- `Base64ImageEncoder` - Base64 encoding for Docker models

### Storage

- `FileSystemImageStorage` - Local file storage
- `AzureBlobStorage` - Azure Blob Storage implementation
- `S3ImageStorage` - AWS S3 implementation

### Logging

- `SerilogLogger` - Serilog implementation
- `ApplicationInsightsLogger` - Azure Application Insights

## 5. API Layer (`ChickenDetectionApp.Api`)

### Controllers

- `DetectionController` - HTTP endpoints for detection
- `HealthController` - Health checks
- `ConfigurationController` - Configuration management

### Middleware

- `ExceptionHandlingMiddleware` - Global exception handling
- `RequestLoggingMiddleware` - Request/response logging
- `AuthenticationMiddleware` - API authentication

## 6. Windows Service Host (`ChickenDetectionApp.Service`)

### Service Implementation

- `ChickenDetectionService` - Windows Service implementation
- `ServiceHost` - Service lifecycle management
- `BackgroundProcessor` - Background image processing

## 7. Dependency Injection Configuration

### Service Registration Strategy

```csharp
// Configuration binding
services.Configure<DetectionOptions>(configuration.GetSection("Detection"));
services.Configure<DockerModelOptions>(configuration.GetSection("DockerModels"));
services.Configure<StorageOptions>(configuration.GetSection("Storage"));

// Core services
services.AddScoped<IDetectionService, DetectionService>();
services.AddScoped<IConfigurationService, ConfigurationService>();

// Model selection based on options
services.AddScoped<IObjectDetector>(provider =>
{
    var detectionOptions = provider.GetRequiredService<IOptions<DetectionOptions>>().Value;
    return detectionOptions.ModelType switch
    {
        "DockerGpt" => provider.GetRequiredService<DockerGptDetector>(),
        "Onnx" => provider.GetRequiredService<OnnxObjectDetector>(),
        "TensorFlow" => provider.GetRequiredService<TensorFlowObjectDetector>(),
        _ => provider.GetRequiredService<DockerGptDetector>()
    };
});

// Infrastructure services
services.AddScoped<DockerGptDetector>();
services.AddScoped<OnnxObjectDetector>();
services.AddScoped<TensorFlowObjectDetector>();
services.AddScoped<IDockerModelClient, DockerModelClient>();
services.AddScoped<IModelSelector, ModelSelector>();
services.AddScoped<IImageProcessor, OpenCvImageProcessor>();
services.AddScoped<IImageStorage, FileSystemImageStorage>();

// Docker model services
services.AddScoped<ModelRegistry>();
services.AddScoped<DockerModelHealthChecker>();

// Logging
services.AddLogging(builder => builder.AddSerilog());
```

## 8. Configuration Management

### Development Configuration Strategy

#### Local Secrets Store (Development)

- **Primary**: User Secrets Store (`dotnet user-secrets`)
- **Fallback**: `local.settings.json` for non-sensitive configuration
- **Integration Tests**: Single JSON configuration file

#### Configuration Files Structure

**appsettings.json (Base Configuration)**

```json
{
  "Detection": {
    "ModelType": "DockerGpt",
    "ConfidenceThreshold": 0.7,
    "SupportedFormats": ["jpg", "png", "bmp"],
    "MaxImageSize": "10MB"
  },
  "DockerModels": {
    "DefaultModel": "ai/deepseek-r1-distill-llama",
    "AvailableModels": [
      {
        "Name": "ai/deepseek-r1-distill-llama",
        "Id": "88795a9b69fc",
        "Parameters": "8.03B",
        "Size": "4.58GiB",
        "IsDefault": true
      },
      {
        "Name": "ai/qwen3",
        "Id": "18e5114fc13b",
        "Parameters": "751.63M",
        "Size": "456.11MiB",
        "IsDefault": false
      },
      {
        "Name": "ai/gemma3-qat",
        "Id": "b3752411b3bb",
        "Parameters": "3.88B",
        "Size": "2.93GiB",
        "IsDefault": false
      }
    ],
    "RequestTimeout": "00:02:00",
    "MaxRetries": 3
  },
  "Storage": {
    "Type": "FileSystem",
    "Path": "C:\\Images"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

**local.settings.json (Development Fallback)**

```json
{
  "IsEncrypted": false,
  "Values": {
    "DockerModels__DockerEndpoint": "npipe://./pipe/docker_engine",
    "Storage__ConnectionString": "UseDevelopmentStorage=true",
    "Detection__ModelPath": "models/chicken_detection.onnx"
  }
}
```

**User Secrets (Development - Sensitive Data)**

```bash
# Set via dotnet user-secrets
dotnet user-secrets set "DockerModels:DockerEndpoint" "npipe://./pipe/docker_engine"
dotnet user-secrets set "Storage:ConnectionString" "UseDevelopmentStorage=true"
dotnet user-secrets set "Detection:ModelPath" "models/chicken_detection.onnx"
```

**Integration Test Configuration (test-settings.json)**

```json
{
  "Detection": {
    "ModelType": "DockerGpt",
    "ModelPath": "test-models/chicken_detection.onnx",
    "ConfidenceThreshold": 0.5,
    "SupportedFormats": ["jpg", "png"],
    "MaxImageSize": "5MB"
  },
  "DockerModels": {
    "DefaultModel": "ai/qwen3",
    "DockerEndpoint": "npipe://./pipe/docker_engine",
    "RequestTimeout": "00:01:00",
    "MaxRetries": 1
  },
  "Storage": {
    "Type": "FileSystem",
    "Path": "C:\\TestImages"
  }
}
```

## 9. Logging Strategy

### Structured Logging with Serilog

- Request/Response logging
- Performance metrics
- Error tracking
- Audit trails
- Correlation IDs

### Log Levels

- `Trace` - Detailed debugging
- `Debug` - Development debugging
- `Information` - General application flow
- `Warning` - Recoverable issues
- `Error` - Unrecoverable errors
- `Critical` - System failures

## 10. Error Handling & Resilience

### Exception Types

- `DetectionException` - Detection-specific errors
- `ModelLoadException` - Model loading failures
- `ImageProcessingException` - Image processing errors
- `ConfigurationException` - Configuration errors

### Resilience Patterns

- Retry policies for external dependencies
- Circuit breaker for model inference
- Timeout handling
- Graceful degradation

## 11. Testing Strategy

### Unit Tests

- Domain logic testing
- Service layer testing
- Mock external dependencies

### Integration Tests

- End-to-end detection pipeline
- Database integration
- External service integration

### Performance Tests

- Load testing
- Memory usage profiling
- Model inference benchmarking

## 12. Deployment Options

### Windows Service

- Self-contained deployment
- Service installation/removal
- Automatic startup
- Service recovery options

### Azure Functions

- HTTP-triggered functions
- Blob-triggered functions
- Consumption/App Service plans
- Managed identity integration

### Container Deployment

- Docker containerization
- Kubernetes deployment
- Azure Container Instances
- AKS (Azure Kubernetes Service)

## 13. Security Considerations

### Authentication & Authorization

- API key authentication
- Azure AD integration
- Role-based access control

### Data Protection

- Image encryption at rest
- Secure model storage
- HTTPS enforcement
- Input validation

## 14. Monitoring & Observability

### Application Insights Integration

- Custom telemetry
- Performance counters
- Dependency tracking
- Exception tracking

### Health Checks

- Model availability
- Storage connectivity
- External service health
- Resource utilization

## 15. Performance Optimization

### Caching Strategy

- Model caching
- Result caching
- Configuration caching
- Memory management

### Async/Await Patterns

- Non-blocking I/O
- Parallel processing
- Background tasks
- Cancellation tokens

## 16. Configuration for Different Hosts

### Windows Service Configuration

```csharp
public class WindowsServiceConfiguration
{
    public string ServiceName { get; set; }
    public string DisplayName { get; set; }
    public string Description { get; set; }
    public bool AutoStart { get; set; }
}
```

### Azure Functions Configuration

```csharp
public class AzureFunctionsConfiguration
{
    public string FunctionAppName { get; set; }
    public string StorageConnectionString { get; set; }
    public string BlobContainerName { get; set; }
}
```

## 17. Docker Model Implementation Details

### DockerGptDetector Implementation

```csharp
public class DockerGptDetector : IObjectDetector
{
    private readonly IDockerModelClient _dockerClient;
    private readonly IModelSelector _modelSelector;
    private readonly IPromptService _promptService;
    private readonly IResponseParserService _responseParser;
    private readonly ILogger<DockerGptDetector> _logger;

    public async Task<DetectionResult> DetectAsync(byte[] imageData, DetectionRequest request)
    {
        var selectedModel = await _modelSelector.SelectModelAsync(request);
        var base64Image = Convert.ToBase64String(imageData);

        var prompt = await _promptService.BuildDetectionPromptAsync(request);
        var response = await _dockerClient.SendRequestAsync(selectedModel, prompt, base64Image);

        return await _responseParser.ParseDetectionResponseAsync(response, request);
    }
}
```

### Model Selection Strategy

```csharp
public class ModelSelector : IModelSelector
{
    private readonly ModelRegistry _registry;
    private readonly IOptions<DockerModelOptions> _options;

    public ModelSelector(ModelRegistry registry, IOptions<DockerModelOptions> options)
    {
        _registry = registry;
        _options = options;
    }

    public async Task<DockerModel> SelectModelAsync(DetectionRequest request)
    {
        // Strategy 1: Use specific model if requested
        if (!string.IsNullOrEmpty(request.PreferredModel))
        {
            return _registry.GetModel(request.PreferredModel);
        }

        // Strategy 2: Use default model from options
        var defaultModelName = _options.Value.DefaultModel;
        return _registry.GetModel(defaultModelName);
    }
}
```

### Docker Model Communication

```csharp
public class DockerModelClient : IDockerModelClient
{
    private readonly DockerClient _dockerClient;
    private readonly ILogger<DockerModelClient> _logger;

    public async Task<string> SendRequestAsync(DockerModel model, string prompt, string base64Image)
    {
        var request = new
        {
            model = model.Name,
            messages = new[]
            {
                new { role = "user", content = $"{prompt}\n\nImage: data:image/jpeg;base64,{base64Image}" }
            },
            max_tokens = 1000,
            temperature = 0.1
        };

        var response = await _dockerClient.Containers.ExecCreateAsync(
            model.ContainerId,
            new ContainerExecCreateParameters
            {
                Cmd = new[] { "python", "inference.py", JsonSerializer.Serialize(request) },
                AttachStdout = true,
                AttachStderr = true
            });

        return await ProcessResponseAsync(response);
    }
}
```

### Model Registry

```csharp
public class ModelRegistry
{
    private readonly List<DockerModel> _models;
    private readonly IOptions<DockerModelOptions> _options;

    public ModelRegistry(IOptions<DockerModelOptions> options)
    {
        _options = options;
        _models = LoadModelsFromOptions();
    }

    private List<DockerModel> LoadModelsFromOptions()
    {
        return _options.Value.AvailableModels.Select(config => new DockerModel
        {
            Name = config.Name,
            Id = config.Id,
            ContainerId = config.Id, // Assuming container ID matches model ID
            IsAvailable = true,
            LastHealthCheck = DateTime.UtcNow
        }).ToList();
    }

    public DockerModel GetModel(string modelName)
    {
        return _models.FirstOrDefault(m => m.Name == modelName)
               ?? throw new ModelNotFoundException($"Model {modelName} not found");
    }

    public IEnumerable<DockerModel> GetAvailableModels()
    {
        return _models.Where(m => m.IsAvailable);
    }
}
```

### Health Monitoring

```csharp
public class DockerModelHealthChecker : IHealthCheck
{
    private readonly IDockerModelClient _dockerClient;
    private readonly ModelRegistry _registry;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var models = _registry.GetAvailableModels();
            var healthyModels = new List<string>();
            var unhealthyModels = new List<string>();

            foreach (var model in models)
            {
                if (await IsModelHealthyAsync(model))
                {
                    healthyModels.Add(model.Name);
                }
                else
                {
                    unhealthyModels.Add(model.Name);
                }
            }

            var data = new Dictionary<string, object>
            {
                ["healthy_models"] = healthyModels,
                ["unhealthy_models"] = unhealthyModels,
                ["total_models"] = models.Count()
            };

            return healthyModels.Any()
                ? HealthCheckResult.Healthy("Docker models are available", data)
                : HealthCheckResult.Unhealthy("No healthy Docker models available", data: data);
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Docker model health check failed", ex);
        }
    }
}
```

### Configuration Classes

```csharp
public class DetectionOptions
{
    public const string SectionName = "Detection";

    public string ModelType { get; set; } = "DockerGpt";
    public string ModelPath { get; set; } = string.Empty;
    public double ConfidenceThreshold { get; set; } = 0.7;
    public string[] SupportedFormats { get; set; } = { "jpg", "png", "bmp" };
    public string MaxImageSize { get; set; } = "10MB";
}

public class DockerModelOptions
{
    public const string SectionName = "DockerModels";

    public string DefaultModel { get; set; } = string.Empty;
    public List<DockerModelConfig> AvailableModels { get; set; } = new();
    public string DockerEndpoint { get; set; } = string.Empty;
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxRetries { get; set; } = 3;
}

public class DockerModelConfig
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Parameters { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public bool IsDefault { get; set; } = false;
}

public class StorageOptions
{
    public const string SectionName = "Storage";

    public string Type { get; set; } = "FileSystem";
    public string Path { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}

public class DockerModel
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string ContainerId { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = false;
    public DateTime LastHealthCheck { get; set; } = DateTime.UtcNow;
}
```

### Integration Test Configuration Setup

```csharp
public class TestConfigurationBuilder
{
    public static IConfiguration BuildTestConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("test-settings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
    }
}

// Usage in integration tests
[Test]
public async Task DetectionService_ShouldDetectChickens_WithTestConfiguration()
{
    // Arrange
    var configuration = TestConfigurationBuilder.BuildTestConfiguration();
    var services = new ServiceCollection();

    // Configure services with test configuration
    services.Configure<DetectionOptions>(configuration.GetSection("Detection"));
    services.Configure<DockerModelOptions>(configuration.GetSection("DockerModels"));

    // Add other services...
    var serviceProvider = services.BuildServiceProvider();

    // Act & Assert
    // Test implementation...
}
```

## 18. GPT Prompt Strategy & Response Parsing

### Prompt Templates

```csharp
public class PromptService : IPromptService
{
    private readonly IOptions<DetectionOptions> _options;
    private readonly ILogger<PromptService> _logger;

    public async Task<string> BuildDetectionPromptAsync(DetectionRequest request)
    {
        return request.DetectionType switch
        {
            DetectionType.ChickenCount => BuildChickenCountPrompt(request),
            DetectionType.ObjectPresence => BuildObjectPresencePrompt(request),
            DetectionType.GeneralDetection => BuildGeneralDetectionPrompt(request),
            _ => BuildDefaultPrompt(request)
        };
    }

    private string BuildChickenCountPrompt(DetectionRequest request)
    {
        return $@"Please analyze this image and tell me exactly how many chickens you can find in this picture.

Please respond in the following JSON format:
{{
    ""chicken_count"": <number>,
    ""confidence"": <0.0 to 1.0>,
    ""locations"": [""description of where each chicken is located""],
    ""notes"": ""any additional observations""
}}

If you cannot see any chickens, respond with chicken_count: 0. Be precise and only count actual chickens, not other birds or objects that might look similar.";
    }

    private string BuildObjectPresencePrompt(DetectionRequest request)
    {
        var objectTypes = string.Join(", ", request.TargetObjects);
        return $@"Look at this image and tell me if you can find any of these objects: {objectTypes}.

Please respond with ONLY 'YES' or 'NO' - no other text.

If you see any of the specified objects, respond 'YES'.
If you do not see any of the specified objects, respond 'NO'.";
    }

    private string BuildGeneralDetectionPrompt(DetectionRequest request)
    {
        return $@"Please analyze this image and identify all objects you can see.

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
    }

    private string BuildDefaultPrompt(DetectionRequest request)
    {
        return $@"Please analyze this image and tell me what you can see.

Respond in JSON format with:
{{
    ""objects_detected"": [""list of objects found""],
    ""confidence"": <0.0 to 1.0>,
    ""description"": ""<brief description of the scene>""
}}";
    }
}
```

### Response Parser Implementation

```csharp
public class ResponseParserService : IResponseParserService
{
    private readonly ILogger<ResponseParserService> _logger;

    public async Task<DetectionResult> ParseDetectionResponseAsync(string gptResponse, DetectionRequest request)
    {
        try
        {
            return request.DetectionType switch
            {
                DetectionType.ChickenCount => ParseChickenCountResponse(gptResponse),
                DetectionType.ObjectPresence => ParseObjectPresenceResponse(gptResponse),
                DetectionType.GeneralDetection => ParseGeneralDetectionResponse(gptResponse),
                _ => ParseDefaultResponse(gptResponse)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse GPT response: {Response}", gptResponse);
            return CreateErrorResult("Failed to parse detection response");
        }
    }

    private DetectionResult ParseChickenCountResponse(string response)
    {
        // Try to extract JSON from response
        var jsonMatch = Regex.Match(response, @"\{.*\}", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            var jsonResponse = JsonSerializer.Deserialize<ChickenCountResponse>(jsonMatch.Value);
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
                }
            };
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
                }
            };
        }

        return CreateErrorResult("Could not parse chicken count from response");
    }

    private DetectionResult ParseObjectPresenceResponse(string response)
    {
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
            }
        };
    }

    private DetectionResult ParseGeneralDetectionResponse(string response)
    {
        var jsonMatch = Regex.Match(response, @"\{.*\}", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            var jsonResponse = JsonSerializer.Deserialize<GeneralDetectionResponse>(jsonMatch.Value);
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
                ImageDescription = jsonResponse.ImageDescription
            };
        }

        return CreateErrorResult("Could not parse general detection response");
    }

    private DetectionResult CreateErrorResult(string errorMessage)
    {
        return new DetectionResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            ObjectCount = 0,
            Confidence = 0.0
        };
    }
}
```

### Response Models

```csharp
public class ChickenCountResponse
{
    [JsonPropertyName("chicken_count")]
    public int ChickenCount { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("locations")]
    public List<string> Locations { get; set; } = new();

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;
}

public class GeneralDetectionResponse
{
    [JsonPropertyName("objects_found")]
    public List<ObjectDetection> ObjectsFound { get; set; } = new();

    [JsonPropertyName("total_objects")]
    public int TotalObjects { get; set; }

    [JsonPropertyName("image_description")]
    public string ImageDescription { get; set; } = string.Empty;
}

public class ObjectDetection
{
    [JsonPropertyName("object_type")]
    public string ObjectType { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("count")]
    public int Count { get; set; }
}
```

### Detection Request Types

```csharp
public enum DetectionType
{
    ChickenCount,
    ObjectPresence,
    GeneralDetection,
    Custom
}

public class DetectionRequest
{
    public DetectionType DetectionType { get; set; } = DetectionType.ChickenCount;
    public List<string> TargetObjects { get; set; } = new();
    public string PreferredModel { get; set; } = string.Empty;
    public string CustomPrompt { get; set; } = string.Empty;
    public double ConfidenceThreshold { get; set; } = 0.7;
}
```

### Service Registration Updates

```csharp
// Add prompt and parsing services
services.AddScoped<IPromptService, PromptService>();
services.AddScoped<IResponseParserService, ResponseParserService>();
```

This architecture provides a solid foundation for a scalable, maintainable chicken detection application that can be deployed as a Windows Service or Azure Functions, following Microsoft best practices for .NET 8 applications. The Docker model integration allows for easy switching between different AI models hosted in Docker Desktop while maintaining clean separation of concerns and dependency injection patterns. The prompt strategy ensures optimal GPT responses for different detection scenarios.
