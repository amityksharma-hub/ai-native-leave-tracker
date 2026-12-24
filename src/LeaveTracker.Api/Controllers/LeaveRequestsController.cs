using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveTracker.Api.Controllers;

[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController(ILeaveRequestService requests, IApprovalService approvals) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Create(CreateLeaveRequestDto request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await requests.SubmitAsync(request, cancellationToken));

    [HttpPost("{id:int}/approve")]
    public Task<LeaveRequestDto> Approve(int id, ApproveRequestDto body, CancellationToken cancellationToken) =>
        approvals.ApproveAsync(id, body.ManagerId!.Value, cancellationToken);

    [HttpPost("{id:int}/reject")]
    public Task<LeaveRequestDto> Reject(int id, RejectRequestDto body, CancellationToken cancellationToken) =>
        approvals.RejectAsync(id, body.ManagerId!.Value, body.Comment, cancellationToken);
}
