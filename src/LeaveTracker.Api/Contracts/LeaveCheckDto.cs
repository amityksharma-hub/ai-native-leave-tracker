namespace LeaveTracker.Api.Contracts;

/// <summary>What a request would cost, without saving it. AvailableAfter is null for Sick leave.</summary>
public record LeaveCheckDto(int WorkingDays, int? AvailableAfter);
