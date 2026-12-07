# OpenAI Realtime Agents API

ASP.NET Core Web API for OpenAI chat completions and realtime sessions. This API serves as the backend for the OpenAI Realtime Agents project.

## Setup

1. Install the .NET SDK 9.0 or later
2. Clone the repository
3. Navigate to the API project directory:
   ```bash
   cd OpenAIRealtimeAgents.API
   ```

## Configuration

### OpenAI API Key

The API requires an OpenAI API key to function. You can configure it in one of these ways:

1. Using User Secrets (Development):
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "OpenAI:ApiKey" "your-api-key-here"
   ```

2. Using Environment Variables:
   ```bash
   set OPENAI__APIKEY=your-api-key-here    # Windows
   export OPENAI__APIKEY=your-api-key-here  # Linux/macOS
   ```

3. Directly in appsettings.json (not recommended for production)

## Running the Application

Start both the API and frontend with a single command:
```bash
dotnet run
```

This will:
1. Start the ASP.NET Core API at http://localhost:5065 (Swagger UI at /swagger)
2. Install frontend dependencies (if needed)
3. Start the Next.js frontend at http://localhost:3000

## API Endpoints

### Chat Completions

- **POST** `/api/chat/completions`
  - Creates a new chat completion
  - Request body:
    ```json
    {
      "model": "string",
      "messages": [
        {
          "role": "string",
          "content": "string"
        }
      ]
    }
    ```

### Realtime Sessions

- **GET** `/api/session`
  - Creates a new realtime session
  - Returns session information for realtime interactions

## CORS Configuration

The API is configured to allow requests from `http://localhost:3000` by default (Next.js frontend). Update the CORS policy in `Program.cs` if you need to allow other origins.
