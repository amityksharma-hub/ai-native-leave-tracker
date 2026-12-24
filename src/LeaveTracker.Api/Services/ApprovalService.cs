using System.Collections.Concurrent;
using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Api.Services;

public class ApprovalService(LeaveTrackerDbContext db, IBalanceCalculator balances, TimeProvider time) : IApprovalService
{
    private const int MaxCommentLength = 200;

    // One decision per employee at a time, so two approvals cannot both pass the balance check.
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> DecisionLocks = new();

    public async Task<IReadOnlyList<PendingRequestDto>> GetPendingAsync(int managerId, CancellationToken cancellationToken = default)
    {
        if (!await db.Employees.AnyAsync(e => e.Id == managerId, cancellationToken))
            throw new LeaveRuleException(RuleKind.NotFound, "Manager not found.");

        var pending = await db.LeaveRequests.AsNoTracking()
            .Include(r => r.Employee)
            .Where(r => r.Status == LeaveStatus.Pending && r.Employee!.ManagerId == managerId)
            .OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);

        var rows = new List<PendingRequestDto>();
        foreach (var r in pending)
        {
            var employee = r.Employee!;
            var remaining = employee.AnnualAllowance
                - await balances.ApprovedAnnualDaysAsync(employee.Id, r.StartDate.Year, cancellationToken);
            var teamOff = await db.LeaveRequests
                .Where(o => o.Status == LeaveStatus.Approved
                    && o.EmployeeId != employee.Id && o.Employee!.ManagerId == managerId
                    && o.StartDate <= r.EndDate && o.EndDate >= r.StartDate)
                .Select(o => o.EmployeeId)
                .Distinct()
                .CountAsync(cancellationToken);

            rows.Add(new PendingRequestDto(
                r.Id, r.EmployeeId, employee.Name, r.StartDate, r.EndDate, r.Type, r.Reason, r.WorkingDays,
                r.Status, r.ManagerComment, r.CreatedAt, r.DecidedAt, remaining, teamOff));
        }
        return rows;
    }

    public Task<LeaveRequestDto> ApproveAsync(int requestId, int managerId, CancellationToken cancellationToken = default) =>
        DecideAsync(requestId, managerId, async request =>
        {
            if (request.Type == LeaveType.Annual)
            {
                var remaining = request.Employee!.AnnualAllowance - await balances.ApprovedAnnualDaysAsync(
                    request.EmployeeId, request.StartDate.Year, cancellationToken);
                if (request.WorkingDays > remaining)
                    throw new LeaveRuleException(RuleKind.Conflict,
                        $"Not enough Annual leave to approve: {Math.Max(0, remaining)} days remaining.");
            }
            request.Status = LeaveStatus.Approved;
        }, cancellationToken);

    public Task<LeaveRequestDto> RejectAsync(int requestId, int managerId, string? comment, CancellationToken cancellationToken = default) =>
        DecideAsync(requestId, managerId, request =>
        {
            var text = comment?.Trim();
            if (string.IsNullOrEmpty(text))
                throw new LeaveRuleException(RuleKind.Validation, "A comment is required to reject a request.", "comment");
            if (text.Length > MaxCommentLength)
                throw new LeaveRuleException(RuleKind.Validation, "Comment must be 200 characters or fewer.", "comment");

            request.ManagerComment = text;
            request.Status = LeaveStatus.Rejected;
            return Task.CompletedTask;
        }, cancellationToken);

    /// <summary>Guards in the data-model.md order: exists, manager, still pending, then the decision's own rule.</summary>
    private async Task<LeaveRequestDto> DecideAsync(
        int requestId, int managerId, Func<LeaveRequest, Task> decide, CancellationToken cancellationToken)
    {
        var employeeId = await db.LeaveRequests.Where(r => r.Id == requestId)
                .Select(r => (int?)r.EmployeeId).SingleOrDefaultAsync(cancellationToken)
            ?? throw new LeaveRuleException(RuleKind.NotFound, "Leave request not found.");

        var gate = DecisionLocks.GetOrAdd(employeeId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            var request = await db.LeaveRequests.Include(r => r.Employee)
                .SingleAsync(r => r.Id == requestId, cancellationToken);

            if (request.Employee!.ManagerId != managerId)
                throw new LeaveRuleException(RuleKind.Forbidden, "Only this employee's manager can decide this request.");
            if (request.Status != LeaveStatus.Pending)
                throw new LeaveRuleException(RuleKind.Conflict, "This request has already been decided.");

            await decide(request);
            request.DecidedAt = time.GetUtcNow().UtcDateTime;
            await db.SaveChangesAsync(cancellationToken);
            return request.ToDto(request.Employee.Name);
        }
        finally
        {
            gate.Release();
        }
    }
}
