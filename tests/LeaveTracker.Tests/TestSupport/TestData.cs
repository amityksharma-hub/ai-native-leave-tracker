using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;

namespace LeaveTracker.Tests.TestSupport;

public static class TestData
{
    public static Employee AddManager(this LeaveTrackerDbContext db, string name = "Maria Manager") =>
        db.Save(new Employee { Name = name });

    public static Employee AddEmployee(this LeaveTrackerDbContext db, Employee manager, string name) =>
        db.Save(new Employee { Name = name, ManagerId = manager.Id });

    public static LeaveRequest AddRequest(
        this LeaveTrackerDbContext db, Employee employee, DateOnly start, DateOnly end, int workingDays,
        LeaveType type = LeaveType.Annual, LeaveStatus status = LeaveStatus.Pending, DateTime? createdAt = null)
    {
        var request = new LeaveRequest
        {
            EmployeeId = employee.Id,
            StartDate = start,
            EndDate = end,
            WorkingDays = workingDays,
            Type = type,
            Status = status,
            CreatedAt = createdAt ?? new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        };
        db.LeaveRequests.Add(request);
        db.SaveChanges();
        return request;
    }

    private static Employee Save(this LeaveTrackerDbContext db, Employee employee)
    {
        db.Employees.Add(employee);
        db.SaveChanges();
        return employee;
    }
}
