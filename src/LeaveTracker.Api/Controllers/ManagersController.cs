using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveTracker.Api.Controllers;

[ApiController]
[Route("api/managers")]
public class ManagersController(IApprovalService approvals) : ControllerBase
{
    [HttpGet("{id:int}/pending")]
    public Task<IReadOnlyList<PendingRequestDto>> GetPending(int id, CancellationToken cancellationToken) =>
        approvals.GetPendingAsync(id, cancellationToken);
}
