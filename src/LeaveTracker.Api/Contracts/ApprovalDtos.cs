using System.ComponentModel.DataAnnotations;
using LeaveTracker.Api.Domain;

namespace LeaveTracker.Api.Contracts;

public record PendingRequestDto(
    int Id, int EmployeeId, string EmployeeName, DateOnly StartDate, DateOnly EndDate, LeaveType Type,
    string? Reason, int WorkingDays, LeaveStatus Status, string? ManagerComment,
    DateTime CreatedAt, DateTime? DecidedAt, int RemainingBalance, int TeamMembersOff)
    : LeaveRequestDto(Id, EmployeeId, EmployeeName, StartDate, EndDate, Type, Reason, WorkingDays,
        Status, ManagerComment, CreatedAt, DecidedAt);

/// <summary>Nullable so a missing managerId is a 400, not a 403 for manager 0.</summary>
public record ApproveRequestDto
{
    [Required(ErrorMessage = "managerId is required.")]
    public int? ManagerId { get; init; }
}

/// <summary>The comment is checked in the service, after the 404, 403 and 409 guards.</summary>
public record RejectRequestDto
{
    [Required(ErrorMessage = "managerId is required.")]
    public int? ManagerId { get; init; }

    public string? Comment { get; init; }
}
