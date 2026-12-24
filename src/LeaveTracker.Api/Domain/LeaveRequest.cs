namespace LeaveTracker.Api.Domain;

public class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public LeaveType Type { get; set; }
    public string? Reason { get; set; }
    public int WorkingDays { get; set; }
    public LeaveStatus Status { get; set; }
    public string? ManagerComment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DecidedAt { get; set; }

    public Employee? Employee { get; set; }
}
