using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveTracker.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeService employees, ILeaveRequestService requests) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<EmployeeDto>> GetAll(CancellationToken cancellationToken) =>
        employees.GetAllAsync(cancellationToken);

    [HttpGet("{id:int}/balance")]
    public Task<BalanceDto> GetBalance(int id, CancellationToken cancellationToken) =>
        employees.GetBalanceAsync(id, cancellationToken);

    [HttpGet("{id:int}/leave-requests")]
    public Task<IReadOnlyList<LeaveRequestDto>> GetRequests(int id, CancellationToken cancellationToken) =>
        requests.ListForEmployeeAsync(id, cancellationToken);
}
