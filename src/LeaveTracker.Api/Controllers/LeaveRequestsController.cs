using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveTracker.Api.Controllers;

[ApiController]
[Route("api/leave-requests")]
public class LeaveRequestsController(ILeaveRequestService requests) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Create(CreateLeaveRequestDto request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await requests.SubmitAsync(request, cancellationToken));
}
