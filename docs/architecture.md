# Architecture

## API Design

```mermaid
graph TD
    Client[Web Client] --> API[ASP.NET Core API]
    API --> OpenAI[OpenAI API]
    
    subgraph ASP.NET Core API
        ChatController[ChatController]
        SessionController[SessionController]
        OpenAIService[OpenAIService]
        ChatController --> OpenAIService
        SessionController --> OpenAIService
    end

    subgraph Services
        OpenAIService --> OpenAI
    end
```

## Components

### API Controllers
- **ChatController**: Handles chat completion requests
  - POST /api/chat/completions - Creates a new chat completion
- **SessionController**: Manages OpenAI sessions
  - GET /api/session - Creates a new realtime session

### Services
- **OpenAIService**: Encapsulates OpenAI API interactions
  - Manages API key and authentication
  - Handles chat completions
  - Creates realtime sessions

## Configuration
- OpenAI API configuration stored in appsettings.json
- Environment variables for sensitive data (API keys)

## Error Handling
- Global exception middleware
- Consistent error response format
- Detailed logging for debugging
