using Microsoft.AspNetCore.Mvc;
using OpenAIRealtimeAgents.API.Services;

namespace OpenAIRealtimeAgents.API.Controllers;

/// <summary>
/// Controller for OpenAI realtime session management.
/// See architecture diagram in docs/architecture.md for API design.
/// </summary>
[ApiController]
[Route("api/session")]
public class SessionController : ControllerBase
{
    private readonly IOpenAIService _openAIService;
    private readonly ILogger<SessionController> _logger;

    public SessionController(IOpenAIService openAIService, ILogger<SessionController> logger)
    {
        _openAIService = openAIService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new realtime session
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CreateSession()
    {
        try
        {
            var result = await _openAIService.CreateRealtimeSessionAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating realtime session");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
