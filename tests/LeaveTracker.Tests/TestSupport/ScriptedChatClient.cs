using System.Text.Json;
using Microsoft.Extensions.AI;

namespace LeaveTracker.Tests.TestSupport;

/// <summary>Plays the model: each call takes the next scripted step. It never leaves the machine.</summary>
public sealed class ScriptedChatClient : IChatClient
{
    private readonly Queue<Func<CancellationToken, Task<ChatResponse>>> _steps = new();

    public List<IReadOnlyList<ChatMessage>> Calls { get; } = [];
    public IReadOnlyList<AIFunction> Tools { get; private set; } = [];

    /// <summary>Everything the tools sent back to the model, as JSON.</summary>
    public IEnumerable<string> ToolResults => Calls.LastOrDefault()?
        .SelectMany(m => m.Contents).OfType<FunctionResultContent>()
        .Select(r => JsonSerializer.Serialize(r.Result)) ?? [];

    public ScriptedChatClient Say(string text) =>
        Then(_ => Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, text))));

    public ScriptedChatClient CallTool(string name, Dictionary<string, object?>? arguments = null) =>
        Then(_ => Task.FromResult(new ChatResponse(new ChatMessage(
            ChatRole.Assistant, [new FunctionCallContent(Guid.NewGuid().ToString(), name, arguments)]))));

    public ScriptedChatClient Fail(Exception exception) => Then(_ => Task.FromException<ChatResponse>(exception));

    public ScriptedChatClient Hang() => Then(async token =>
    {
        await Task.Delay(Timeout.Infinite, token);
        throw new InvalidOperationException("unreachable");
    });

    private ScriptedChatClient Then(Func<CancellationToken, Task<ChatResponse>> step)
    {
        _steps.Enqueue(step);
        return this;
    }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Calls.Add([.. messages]);
        Tools = options?.Tools?.OfType<AIFunction>().ToList() ?? [];
        return _steps.Dequeue()(cancellationToken);
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
}
