# Chicken Detection App

A .NET 8 application for detecting chickens and other objects in images using Docker-hosted GPT models.

## Project Structure

```
ChickenDetectionApp/
├── src/
│   ├── ChickenDetectionApp.Core/           # Domain layer
│   │   ├── Entities/                       # Domain entities
│   │   ├── Interfaces/                     # Domain interfaces
│   │   └── ValueObjects/                   # Value objects
│   ├── ChickenDetectionApp.Application/   # Application layer
│   │   ├── Services/                       # Application services
│   │   └── DTOs/                           # Data transfer objects
│   ├── ChickenDetectionApp.Infrastructure/ # Infrastructure layer
│   │   ├── Detectors/                      # AI/ML detectors
│   │   ├── Docker/                         # Docker model integration
│   │   ├── ImageProcessing/               # Image processing
│   │   └── Storage/                        # Storage implementations
│   ├── ChickenDetectionApp.Api/          # API layer
│   │   ├── Controllers/                    # API controllers
│   │   └── Middleware/                     # Custom middleware
│   └── ChickenDetectionApp.Service/       # Windows Service host
├── tests/
│   ├── ChickenDetectionApp.UnitTests/     # Unit tests
│   └── ChickenDetectionApp.IntegrationTests/ # Integration tests
├── docs/                                    # Documentation
└── plan.md                                  # Architecture plan
```

## Clean Architecture Layers

### Core (Domain Layer)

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

## Key Features

- **Docker Model Integration**: Support for local Docker-hosted GPT models
- **Model Switching**: Easy switching between different AI models
- **Prompt Optimization**: Specialized prompts for different detection scenarios
- **Structured Responses**: JSON parsing for consistent data format
- **Configuration Management**: IOptions pattern with local secrets store
- **Health Monitoring**: Docker model health checks
- **Multiple Deployment Options**: Windows Service, Azure Functions, Docker containers

## Getting Started

1. **Prerequisites**:

   - .NET 8 SDK
   - Docker Desktop with AI models
   - Visual Studio 2022 or VS Code

2. **Build the solution**:

   ```bash
   dotnet build
   ```

3. **Run tests**:

   ```bash
   dotnet test
   ```

4. **Configure Docker models**:
   - Ensure Docker Desktop is running
   - Configure models in `appsettings.json`
   - Set sensitive configuration via user secrets

## Configuration

The application uses a layered configuration approach:

- **Base Configuration**: `appsettings.json`
- **Development**: User Secrets Store + `local.settings.json`
- **Testing**: `test-settings.json`

## Architecture Principles

- **Clean Architecture**: Clear separation of concerns
- **Dependency Injection**: IoC container for loose coupling
- **Single Responsibility**: Each class has one reason to change
- **Interface Segregation**: Small, focused interfaces
- **Dependency Inversion**: Depend on abstractions, not concretions

## Development Workflow

1. **Local Development**: Use user secrets for sensitive data
2. **Testing**: Single JSON configuration file for integration tests
3. **Deployment**: Support for Windows Service and Azure Functions
4. **Monitoring**: Health checks and structured logging
