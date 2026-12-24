using LeaveTracker.Api.Contracts;

namespace LeaveTracker.Api.Services;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> SubmitAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaveRequestDto>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
}
