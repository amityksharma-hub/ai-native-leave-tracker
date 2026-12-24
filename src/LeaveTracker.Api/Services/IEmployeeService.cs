using LeaveTracker.Api.Contracts;

namespace LeaveTracker.Api.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BalanceDto> GetBalanceAsync(int employeeId, CancellationToken cancellationToken = default);
}
