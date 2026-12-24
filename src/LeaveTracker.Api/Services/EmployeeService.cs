using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Data;
using LeaveTracker.Api.Errors;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Api.Services;

public class EmployeeService(LeaveTrackerDbContext db, IBalanceCalculator balances, TimeProvider time) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Employees
            .OrderBy(e => e.Name)
            .Select(e => new EmployeeDto(e.Id, e.Name, e.ManagerId, e.DirectReports.Any()))
            .ToListAsync(cancellationToken);

    public async Task<BalanceDto> GetBalanceAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await db.Employees.AsNoTracking()
                .SingleOrDefaultAsync(e => e.Id == employeeId, cancellationToken)
            ?? throw new LeaveRuleException(RuleKind.NotFound, "Employee not found.");

        var year = time.GetLocalNow().Year;
        var approved = await balances.ApprovedAnnualDaysAsync(employeeId, year, cancellationToken);
        return new BalanceDto(employeeId, year, employee.AnnualAllowance, approved, employee.AnnualAllowance - approved);
    }
}
