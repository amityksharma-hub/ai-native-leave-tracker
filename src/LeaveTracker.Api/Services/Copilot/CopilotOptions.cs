namespace LeaveTracker.Api.Services.Copilot;

public class CopilotOptions
{
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
}
