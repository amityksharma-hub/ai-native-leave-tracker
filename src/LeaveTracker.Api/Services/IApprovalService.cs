using LeaveTracker.Api.Contracts;

namespace LeaveTracker.Api.Services;

public interface IApprovalService
{
    Task<IReadOnlyList<PendingRequestDto>> GetPendingAsync(int managerId, CancellationToken cancellationToken = default);
    Task<LeaveRequestDto> ApproveAsync(int requestId, int managerId, CancellationToken cancellationToken = default);
    Task<LeaveRequestDto> RejectAsync(int requestId, int managerId, string? comment, CancellationToken cancellationToken = default);
}
