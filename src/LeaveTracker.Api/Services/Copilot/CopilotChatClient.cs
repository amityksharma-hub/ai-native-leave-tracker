using LeaveTracker.Api.Errors;
using Microsoft.Extensions.AI;
using OpenAI;

namespace LeaveTracker.Api.Services.Copilot;

public static class CopilotChatClient
{
    /// <summary>The key comes from user-secrets or the environment, never from a committed file.</summary>
    public static IChatClient Create(IConfiguration configuration)
    {
        var key = configuration["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(key)) return new NotSetUpChatClient();

        var model = configuration["OpenAI:Model"] ?? "gpt-4o-mini";
        return new OpenAIClient(key).GetChatClient(model).AsIChatClient();
    }

    private sealed class NotSetUpChatClient : IChatClient
    {
        private static LeaveRuleException NotSetUp() =>
            new(RuleKind.Unavailable, "The Copilot is not set up. You can still use the form.");

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw NotSetUp();

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw NotSetUp();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }
}
