using LeaveTracker.Api.Domain;

namespace LeaveTracker.Api.Contracts;

public static class Mapping
{
    public static LeaveRequestDto ToDto(this LeaveRequest r, string employeeName) => new(
        r.Id, r.EmployeeId, employeeName, r.StartDate, r.EndDate, r.Type, r.Reason, r.WorkingDays,
        r.Status, r.ManagerComment, r.CreatedAt, r.DecidedAt);
}
