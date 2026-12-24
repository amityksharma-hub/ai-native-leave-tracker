using Microsoft.Extensions.AI;

namespace LeaveTracker.Api.Services.Copilot;

public record BalanceAnswer(int Year, int Allowance, int Approved, int Remaining, int Pending, int Available);

/// <summary>
/// What the model may do, built per request. The employee is fixed here, so the model has no way
/// to name another one, and no tool writes anything.
/// </summary>
public class LeaveTools(int employeeId, IEmployeeService employees, IBalanceCalculator balances, TimeProvider time)
{
    public IList<AITool> All() =>
    [
        AIFunctionFactory.Create(GetBalanceAsync, "get_leave_balance",
            "Gets the employee's Annual leave figures for a year. Remaining is what the page shows; " +
            "available also subtracts pending days and is what can still be requested."),
    ];

    private async Task<BalanceAnswer> GetBalanceAsync(int? year = null, CancellationToken cancellationToken = default)
    {
        var wanted = year ?? time.GetLocalNow().Year;
        var allowance = (await employees.GetBalanceAsync(employeeId, cancellationToken)).Allowance;
        var approved = await balances.ApprovedAnnualDaysAsync(employeeId, wanted, cancellationToken);
        var pending = await balances.PendingAnnualDaysAsync(employeeId, wanted, cancellationToken);
        return new(wanted, allowance, approved, allowance - approved, pending, allowance - approved - pending);
    }
}
