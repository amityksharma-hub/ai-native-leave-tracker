using LeaveTracker.Api.Services;

namespace LeaveTracker.Tests.Unit;

/// <summary>Pauses between a rule check and the save, so a missing lock shows up.</summary>
internal sealed class SlowBalances(Func<IBalanceCalculator> inner) : IBalanceCalculator
{
    private int _calls;

    public async Task<int> ApprovedAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default)
    {
        // Read first, then pause, so both callers hold the old total unless something stops them.
        var days = await inner().ApprovedAnnualDaysAsync(employeeId, year, cancellationToken);
        // Different pauses keep the two saves apart on the shared test connection.
        await Task.Delay(Interlocked.Increment(ref _calls) == 1 ? 100 : 300, cancellationToken);
        return days;
    }

    public Task<int> PendingAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default) =>
        inner().PendingAnnualDaysAsync(employeeId, year, cancellationToken);
}
