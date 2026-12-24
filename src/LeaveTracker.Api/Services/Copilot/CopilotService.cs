using System.Globalization;
using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Errors;
using Microsoft.Extensions.AI;

namespace LeaveTracker.Api.Services.Copilot;

public interface ICopilotService
{
    Task<AgentChatResponseDto> ChatAsync(AgentChatRequestDto request, CancellationToken cancellationToken = default);
}

public class CopilotService(
    IChatClient chatClient, IEmployeeService employees, IBalanceCalculator balances, TimeProvider time,
    CopilotOptions options, ILogger<CopilotService> logger, ILeaveRequestService requests) : ICopilotService
{
    private const int HistoryLimit = 20;
    private const int UserLimit = 1000;
    private const int AssistantLimit = 4000;
    private const int ToolRoundLimit = 5;

    public async Task<AgentChatResponseDto> ChatAsync(
        AgentChatRequestDto request, CancellationToken cancellationToken = default)
    {
        var history = Read(request.Messages);
        var employeeId = await RequireEmployeeAsync(request.EmployeeId, cancellationToken);
        var tools = new LeaveTools(employeeId, employees, balances, requests, time);

        // Not disposed: disposing it would dispose the shared client underneath.
        var client = new FunctionInvokingChatClient(chatClient) { MaximumIterationsPerRequest = ToolRoundLimit };

        using var limit = new CancellationTokenSource(options.Timeout, time);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(limit.Token, cancellationToken);
        try
        {
            var response = await client.GetResponseAsync(
                [new ChatMessage(ChatRole.System, Instructions()), .. history],
                new ChatOptions { Tools = tools.All() },
                either.Token);
            return new AgentChatResponseDto(response.Text, tools.Draft);
        }
        catch (Exception exception) when (exception is not LeaveRuleException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "The Copilot could not get a reply.");
            throw new LeaveRuleException(
                RuleKind.Unavailable, "The Copilot is unavailable right now. You can still use the form.");
        }
    }

    /// <summary>data-model.md "ChatMessage": only the recent part of the conversation is used.</summary>
    private static List<ChatMessage> Read(IReadOnlyList<ChatMessageDto?>? messages)
    {
        var recent = messages?.TakeLast(HistoryLimit).ToList() ?? [];
        var valid = recent.Count > 0
            && recent.All(m => m is { Role: "user" or "assistant" } && !string.IsNullOrWhiteSpace(m.Content))
            && recent[^1]!.Role == "user";
        if (!valid) throw Invalid("messages", "Send a message to the Copilot.");

        if (recent.Any(m => m!.Role == "user" && m.Content!.Length > UserLimit))
            throw Invalid("messages", $"Messages must be {UserLimit} characters or fewer.");

        return recent.Select(m => m!).Select(m => m.Role == "user"
                ? new ChatMessage(ChatRole.User, m.Content)
                : new ChatMessage(ChatRole.Assistant, m.Content![..Math.Min(m.Content!.Length, AssistantLimit)]))
            .ToList();
    }

    private async Task<int> RequireEmployeeAsync(int? id, CancellationToken cancellationToken)
    {
        var all = await employees.GetAllAsync(cancellationToken);
        return all.FirstOrDefault(e => e.Id == id && e.ManagerId != null)?.Id
            ?? throw Invalid("employeeId", "Choose an employee who can request leave.");
    }

    private static LeaveRuleException Invalid(string field, string message) =>
        new([new RuleError(field, message)]);

    private string Instructions()
    {
        var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
        // Models are unreliable at weekday arithmetic, so the coming days are listed for them.
        var coming = string.Join(", ", Enumerable.Range(1, 14)
            .Select(i => today.AddDays(i).ToString("dddd yyyy-MM-dd", CultureInfo.InvariantCulture)));

        return string.Create(CultureInfo.InvariantCulture, $"""
            You are the Leave Copilot in a team leave tracker. You help one employee with their own leave.
            Today is {today:dddd d MMMM yyyy}. The coming days are: {coming}.
            "Next Friday" means the first Friday after today.
            - Get every figure from your tools. Never calculate or guess a balance or a number of days.
            - To request leave, call draft_leave_request. If the dates are unclear, ask which days first.
            - You cannot submit, change, approve or cancel a request. Only the employee can submit, by
              pressing Confirm under the draft. Typing "yes" does not submit, so never say it was sent.
            - If a draft is refused, explain why in plain words and suggest an alternative.
            - You can only see this employee's leave. Say so if asked about anyone else.
            - Answer briefly, in plain sentences. You may use bullet points and **bold**, nothing else.
            """);
    }
}
