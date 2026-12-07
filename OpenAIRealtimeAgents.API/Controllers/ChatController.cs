using Microsoft.AspNetCore.Mvc;
using OpenAI.ObjectModels.RequestModels;
using OpenAIRealtimeAgents.API.Services;

namespace OpenAIRealtimeAgents.API.Controllers;

/// <summary>
/// Controller for chat completion endpoints.
/// See architecture diagram in docs/architecture.md for API design.
/// </summary>
[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IOpenAIService openAIService, ILogger<ChatController> logger)
    {
        _openAIService = openAIService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new chat completion
    /// </summary>
    [HttpPost("completions")]
    public async Task<IActionResult> CreateChatCompletion([FromBody] ChatCompletionRequest request)
    {
        try
        {
            var result = await _openAIService.CreateChatCompletionAsync(
                request.Model,
                request.Messages
            );
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating chat completion");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request model for chat completion endpoint
/// </summary>
public class ChatCompletionRequest
{
    public required string Model { get; set; }
    public required List<ChatMessage> Messages { get; set; }
}
