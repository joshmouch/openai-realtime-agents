using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI;
using OpenAI.Managers;
using OpenAI.ObjectModels;
using OpenAI.ObjectModels.RequestModels;
using OpenAI.ObjectModels.ResponseModels;

namespace OpenAIRealtimeAgents.API.Services;

/// <summary>
/// Implementation of OpenAI service for API interactions.
/// See architecture diagram in docs/architecture.md for service relationships.
/// </summary>
public class OpenAIClientService : IOpenAIService
{
    private readonly OpenAIService _openAIClient;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenAIClientService> _logger;

    public OpenAIClientService(IConfiguration configuration, ILogger<OpenAIClientService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        var apiKey = _configuration["OpenAI:ApiKey"] 
            ?? throw new InvalidOperationException("OpenAI API key not configured");
            
        _openAIClient = new OpenAIService(new OpenAiOptions() { ApiKey = apiKey });
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
    }

    public async Task<ChatCompletionCreateResponse> CreateChatCompletionAsync(string model, List<ChatMessage> messages)
    {
        try
        {
            var result = await _openAIClient.ChatCompletion.CreateCompletion(new ChatCompletionCreateRequest
            {
                Messages = messages,
                Model = model,
                N = 1
            });

            if (!result.Successful)
            {
                throw new Exception($"OpenAI API Error: {result.Error?.Message}");
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating chat completion");
            throw;
        }
    }

    public async Task<object> CreateRealtimeSessionAsync()
    {
        try
        {
            var response = await _httpClient.PostAsync(
                "https://api.openai.com/v1/realtime/sessions",
                new StringContent(
                    JsonSerializer.Serialize(new { model = "gpt-4o-realtime-preview-2024-12-17" }),
                    System.Text.Encoding.UTF8,
                    "application/json"
                )
            );

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<object>(content)!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating realtime session");
            throw;
        }
    }
}
