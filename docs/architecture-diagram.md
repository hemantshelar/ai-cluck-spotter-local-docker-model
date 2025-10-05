# Architecture Diagram

## Clean Architecture Layers

```
┌─────────────────────────────────────────────────────────────────┐
│                        API Layer                                │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐   │
│  │   Controllers   │  │   Middleware    │  │   Health        │   │
│  │                 │  │                 │  │   Checks        │   │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                    Application Layer                            │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐   │
│  │   Services      │  │      DTOs       │  │   Interfaces    │   │
│  │                 │  │                 │  │                 │   │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                    Infrastructure Layer                         │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐   │
│  │   Detectors     │  │     Docker      │  │   Storage        │   │
│  │                 │  │                 │  │                 │   │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                      Core (Domain) Layer                        │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐   │
│  │   Entities      │  │   Interfaces    │  │  Value Objects  │   │
│  │                 │  │                 │  │                 │   │
│  └─────────────────┘  └─────────────────┘  └─────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

## Project Dependencies

```
ChickenDetectionApp.Api
├── ChickenDetectionApp.Application
│   └── ChickenDetectionApp.Core
└── ChickenDetectionApp.Infrastructure
    ├── ChickenDetectionApp.Application
    └── ChickenDetectionApp.Core

ChickenDetectionApp.Service
├── ChickenDetectionApp.Application
└── ChickenDetectionApp.Infrastructure

ChickenDetectionApp.UnitTests
├── ChickenDetectionApp.Core
└── ChickenDetectionApp.Application

ChickenDetectionApp.IntegrationTests
├── ChickenDetectionApp.Api
└── ChickenDetectionApp.Service
```

## Key Components

### Core Layer

- **Entities**: `DetectionResult`, `ImageMetadata`, `DetectionRequest`
- **Interfaces**: `IObjectDetector`, `IImageProcessor`, `IDockerModelClient`
- **Value Objects**: `DetectionConfiguration`, `ImageMetadata`

### Application Layer

- **Services**: `DetectionService`, `PromptService`, `ResponseParserService`
- **DTOs**: `DetectionRequestDto`, `DetectionResponseDto`
- **Interfaces**: `IDetectionService`, `IPromptService`

### Infrastructure Layer

- **Detectors**: `DockerGptDetector`, `OnnxObjectDetector`
- **Docker**: `DockerModelClient`, `ModelRegistry`, `ModelSelector`
- **Image Processing**: `OpenCvImageProcessor`, `Base64ImageEncoder`
- **Storage**: `FileSystemImageStorage`, `AzureBlobStorage`

### API Layer

- **Controllers**: `DetectionController`, `HealthController`
- **Middleware**: `ExceptionHandlingMiddleware`, `RequestLoggingMiddleware`

### Service Layer

- **Windows Service**: `ChickenDetectionService`, `ServiceHost`
