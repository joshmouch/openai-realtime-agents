using OpenAI.Interfaces;
using OpenAI.ObjectModels.RequestModels;
using OpenAI.ObjectModels.ResponseModels;

namespace OpenAIRealtimeAgents.API.Services;

/// <summary>
/// Service interface for OpenAI API interactions.
/// See architecture diagram in docs/architecture.md for service relationships.
/// </summary>
public interface IOpenAIService
{
    /// <summary>
    /// Creates a chat completion using the OpenAI API
    /// </summary>
    /// <param name="model">The model to use for completion</param>
    /// <param name="messages">The messages to process</param>
    /// <returns>The chat completion response</returns>
    Task<ChatCompletionCreateResponse> CreateChatCompletionAsync(string model, List<ChatMessage> messages);

    /// <summary>
    /// Creates a new realtime session with OpenAI
    /// </summary>
    /// <returns>The session response data</returns>
    Task<object> CreateRealtimeSessionAsync();
}
