using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Api.Services;

public class BalanceCalculator(LeaveTrackerDbContext db) : IBalanceCalculator
{
    public Task<int> ApprovedAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default) =>
        AnnualDaysAsync(employeeId, year, LeaveStatus.Approved, cancellationToken);

    public Task<int> PendingAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default) =>
        AnnualDaysAsync(employeeId, year, LeaveStatus.Pending, cancellationToken);

    private Task<int> AnnualDaysAsync(int employeeId, int year, LeaveStatus status, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        return db.LeaveRequests
            .Where(r => r.EmployeeId == employeeId && r.Status == status && r.Type == LeaveType.Annual
                && r.StartDate >= first && r.StartDate <= last)
            .SumAsync(r => r.WorkingDays, cancellationToken);
    }
}
