using System.ComponentModel.DataAnnotations;
using LeaveTracker.Api.Domain;

namespace LeaveTracker.Api.Contracts;

public record EmployeeDto(int Id, string Name, int? ManagerId, bool IsManager);

public record BalanceDto(int EmployeeId, int Year, int Allowance, int ApprovedDays, int Remaining);

public record LeaveRequestDto(
    int Id, int EmployeeId, string EmployeeName, DateOnly StartDate, DateOnly EndDate, LeaveType Type,
    string? Reason, int WorkingDays, LeaveStatus Status, string? ManagerComment,
    DateTime CreatedAt, DateTime? DecidedAt);

/// <summary>Required fields are nullable so a missing value is a 400, not a silent default.</summary>
public record CreateLeaveRequestDto
{
    [Required(ErrorMessage = "employeeId is required.")]
    public int? EmployeeId { get; init; }

    [Required(ErrorMessage = "startDate is required.")]
    public DateOnly? StartDate { get; init; }

    [Required(ErrorMessage = "endDate is required.")]
    public DateOnly? EndDate { get; init; }

    [Required(ErrorMessage = "type is required.")]
    public LeaveType? Type { get; init; }

    public string? Reason { get; init; }
}
