namespace LeaveTracker.Api.Domain;

public class Employee
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int? ManagerId { get; set; }
    public int AnnualAllowance { get; set; } = 18;

    public Employee? Manager { get; set; }
    public List<Employee> DirectReports { get; } = [];
    public List<LeaveRequest> LeaveRequests { get; } = [];
}
