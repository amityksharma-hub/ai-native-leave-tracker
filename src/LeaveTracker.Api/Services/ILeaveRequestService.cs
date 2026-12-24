using LeaveTracker.Api.Contracts;

namespace LeaveTracker.Api.Services;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> SubmitAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default);
    /// <summary>Runs every submit rule and saves nothing.</summary>
    Task<LeaveCheckDto> CheckAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LeaveRequestDto>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
}
