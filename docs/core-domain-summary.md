# Core Domain Layer Implementation Summary

## Overview

The Core Domain Layer (`ChickenDetectionApp.Core`) has been implemented with a focus on GPT-based image detection using Docker models. This layer contains the fundamental business logic and domain concepts.

## Entities Created

### 1. DetectionResult

- **Purpose**: Represents the result of an image detection operation
- **Key Properties**:
  - `Success`, `ErrorMessage`, `ObjectCount`, `Confidence`
  - `DetectedObjects`, `ImageDescription`, `ProcessedAt`
  - `ModelUsed`, `PromptUsed`, `RawGptResponse`

### 2. DetectedObject

- **Purpose**: Represents a single detected object in an image
- **Key Properties**:
  - `ObjectType`, `Count`, `Confidence`, `Location`
  - `Locations`, `Notes`, `IsPresent`, `BoundingBox`

### 3. ImageMetadata

- **Purpose**: Contains metadata about an image file
- **Key Properties**:
  - `FileName`, `FilePath`, `FileSizeBytes`, `FileExtension`
  - `Width`, `Height`, `Format`, `CreatedAt`, `ModifiedAt`
  - `IsValid`, `ValidationError`

### 4. DetectionRequest

- **Purpose**: Represents a request for image detection
- **Key Properties**:
  - `ImagePath`, `ImageData`, `DetectionType`, `TargetObjects`
  - `PreferredModel`, `CustomPrompt`, `ConfidenceThreshold`
  - `RequireStructuredResponse`, `CorrelationId`

### 5. ProcessingJob

- **Purpose**: Represents a processing job for the Windows Service
- **Key Properties**:
  - `Id`, `ImagePath`, `Request`, `Status`, `Result`
  - `CreatedAt`, `StartedAt`, `CompletedAt`, `ErrorMessage`
  - `RetryCount`, `MaxRetries`, `ProcessingTime`

### 6. ServiceConfiguration

- **Purpose**: Configuration for the Windows Service
- **Key Properties**:
  - `WatchDirectory`, `SupportedExtensions`, `OutputDirectory`
  - `EnableFileWatching`, `EnableBatchProcessing`, `BatchSize`
  - `MaxConcurrentJobs`, `JobTimeout`, `EnableRetry`

## Value Objects Created

### 1. DetectionConfiguration

- **Purpose**: Configuration for GPT-based detection
- **Key Properties**:
  - `ModelType`, `DefaultModel`, `ConfidenceThreshold`
  - `SupportedFormats`, `MaxImageSize`, `RequestTimeout`
  - `MaxRetries`, `EnableLogging`, `RequireStructuredResponse`

### 2. DockerModelInfo

- **Purpose**: Information about Docker-hosted GPT models
- **Key Properties**:
  - `Name`, `Id`, `ContainerId`, `Parameters`, `Size`
  - `IsDefault`, `IsAvailable`, `LastHealthCheck`, `Status`
  - `DockerEndpoint`, `RequestTimeout`, `MaxRetries`

### 3. BoundingBox

- **Purpose**: Represents object location coordinates
- **Key Properties**: `X`, `Y`, `Width`, `Height`

## Enums Created

### 1. DetectionType

- `ChickenCount`: Count specific objects (e.g., "How many chickens?")
- `ObjectPresence`: Check for presence (e.g., "Is there a dog? YES/NO")
- `GeneralDetection`: General object detection
- `Custom`: Custom prompt-based detection

### 2. DetectionStatus

- `Pending`, `Processing`, `Completed`, `Failed`, `Timeout`, `Cancelled`

### 3. ModelStatus

- `Unknown`, `Available`, `Unavailable`, `Error`, `Starting`, `Stopping`

## Interfaces Created

### Core Detection Interfaces

1. **IGptObjectDetector**: Main interface for GPT-based object detection
2. **IDetectionService**: Main detection service interface
3. **IImageProcessor**: Image processing and loading
4. **IDockerModelClient**: Docker model communication
5. **IPromptService**: GPT prompt generation
6. **IResponseParserService**: GPT response parsing
7. **IModelSelector**: Model selection strategy

### Windows Service Interfaces

8. **IFileWatcherService**: File system monitoring
9. **IJobQueue**: Processing job queue management

## Key Design Principles

### 1. GPT-Focused Design

- All entities and interfaces are designed specifically for GPT-based detection
- Support for different prompt types (chicken count, object presence, general detection)
- Structured response parsing for consistent data format

### 2. Docker Model Integration

- Native support for Docker-hosted GPT models
- Model health monitoring and selection
- Container-based communication

### 3. Windows Service Support

- Processing job management
- File system monitoring
- Batch processing capabilities
- Retry and error handling

### 4. Clean Architecture Compliance

- No external dependencies
- Pure domain logic
- Interface-based design
- Separation of concerns

## Usage Examples

### Basic Detection Request

```csharp
var request = new DetectionRequest
{
    ImagePath = "C:\\Images\\chicken.jpg",
    DetectionType = DetectionType.ChickenCount,
    ConfidenceThreshold = 0.8,
    RequireStructuredResponse = true
};
```

### Processing Job

```csharp
var job = new ProcessingJob
{
    ImagePath = "C:\\Images\\farm.jpg",
    Request = request,
    Status = DetectionStatus.Pending,
    MaxRetries = 3
};
```

### Docker Model Information

```csharp
var model = new DockerModelInfo
{
    Name = "ai/deepseek-r1-distill-llama",
    Id = "88795a9b69fc",
    IsAvailable = true,
    Status = "Available"
};
```

## Next Steps

The Core Domain Layer is now ready for implementation in the Application and Infrastructure layers. The interfaces provide clear contracts for:

1. **Application Layer**: Service implementations
2. **Infrastructure Layer**: Docker model integration
3. **Windows Service**: File monitoring and job processing
4. **API Layer**: HTTP endpoints and controllers

This foundation ensures clean separation of concerns and makes the application highly testable and maintainable.
