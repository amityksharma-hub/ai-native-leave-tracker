namespace LeaveTracker.Api.Services;

/// <summary>Annual leave days used in a calendar year (data-model.md "Derived values").</summary>
public interface IBalanceCalculator
{
    Task<int> ApprovedAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default);
    Task<int> PendingAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default);
}
