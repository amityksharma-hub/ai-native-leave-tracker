using LeaveTracker.Api.Domain;

namespace LeaveTracker.Api.Contracts;

public record ChatMessageDto(string? Role, string? Content);

public record AgentChatRequestDto
{
    public int? EmployeeId { get; init; }
    public IReadOnlyList<ChatMessageDto?>? Messages { get; init; }
}

public record LeaveDraftDto(
    LeaveType Type, DateOnly StartDate, DateOnly EndDate, string? Reason, int WorkingDays, int? AvailableAfter);

public record AgentChatResponseDto(string Reply, LeaveDraftDto? Draft);
