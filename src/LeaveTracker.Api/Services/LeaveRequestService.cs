using System.Collections.Concurrent;
using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Api.Services;

public class LeaveRequestService(LeaveTrackerDbContext db, IBalanceCalculator balances, TimeProvider time) : ILeaveRequestService
{
    private const int MaxReasonLength = 200;

    // One submit per employee at a time, so two quick submits cannot both pass the overlap check.
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> SubmitLocks = new();

    public async Task<LeaveRequestDto> SubmitAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default)
    {
        var gate = SubmitLocks.GetOrAdd(request.EmployeeId ?? 0, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            return await SaveAsync(request, cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<LeaveCheckDto> CheckAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default)
    {
        var valid = await ValidateAsync(request, cancellationToken);
        return new LeaveCheckDto(valid.WorkingDays, valid.Available - valid.WorkingDays);
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> ListForEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var name = await db.Employees.Where(e => e.Id == employeeId).Select(e => e.Name)
                .SingleOrDefaultAsync(cancellationToken)
            ?? throw new LeaveRuleException(RuleKind.NotFound, "Employee not found.");

        var requests = await db.LeaveRequests.AsNoTracking()
            .Where(r => r.EmployeeId == employeeId)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .ToListAsync(cancellationToken);
        return requests.Select(r => r.ToDto(name)).ToList();
    }

    private async Task<LeaveRequestDto> SaveAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken)
    {
        var valid = await ValidateAsync(request, cancellationToken);
        var saved = new LeaveRequest
        {
            EmployeeId = valid.Employee.Id,
            StartDate = valid.From,
            EndDate = valid.To,
            Type = request.Type!.Value,
            Reason = valid.Reason,
            WorkingDays = valid.WorkingDays,
            Status = LeaveStatus.Pending,
            CreatedAt = time.GetUtcNow().UtcDateTime,
        };
        db.LeaveRequests.Add(saved);
        await db.SaveChangesAsync(cancellationToken);
        return saved.ToDto(valid.Employee.Name);
    }

    /// <summary>A request that passed every rule. Available is set for Annual leave only.</summary>
    private record ValidRequest(
        Employee Employee, DateOnly From, DateOnly To, string? Reason, int WorkingDays, int? Available);

    /// <summary>data-model.md "Submission validation": shape rules first, then overlap and balance.</summary>
    private async Task<ValidRequest> ValidateAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken)
    {
        var errors = new List<RuleError>();
        void Refuse(string field, string message) => errors.Add(new RuleError(field, message));

        var employee = await db.Employees
            .SingleOrDefaultAsync(e => e.Id == request.EmployeeId && !e.DirectReports.Any(), cancellationToken);
        if (employee is null) Refuse("employeeId", "Choose an employee who can request leave.");
        if (request.StartDate is null) Refuse("startDate", "startDate is required.");
        if (request.EndDate is null) Refuse("endDate", "endDate is required.");
        if (request.Type is not { } type || !Enum.IsDefined(type)) Refuse("type", "type is required.");

        var workingDays = 0;
        if (request.StartDate is { } start && request.EndDate is { } end)
        {
            var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
            if (end < start) Refuse("endDate", "End date cannot be before the start date.");
            if (start < today) Refuse("startDate", "Leave cannot start in the past.");
            if (end >= start)
            {
                if (start.Year != end.Year)
                {
                    Refuse("dates", "A request cannot span two calendar years.");
                }
                else
                {
                    workingDays = WorkingDays.Count(start, end);
                    if (workingDays == 0) Refuse("dates", "The selected dates contain no working days.");
                }
            }
        }

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        if (reason?.Length > MaxReasonLength) Refuse("reason", "Reason must be 200 characters or fewer.");

        if (errors.Count > 0) throw new LeaveRuleException(errors);

        var from = request.StartDate!.Value;
        var to = request.EndDate!.Value;

        var overlaps = await db.LeaveRequests.AnyAsync(
            r => r.EmployeeId == employee!.Id && r.Status != LeaveStatus.Rejected
                && r.StartDate <= to && r.EndDate >= from,
            cancellationToken);
        if (overlaps) Refuse("dates", "These dates overlap one of your pending or approved requests.");

        int? available = null;
        if (request.Type == LeaveType.Annual)
        {
            available = employee!.AnnualAllowance
                - await balances.ApprovedAnnualDaysAsync(employee.Id, from.Year, cancellationToken)
                - await balances.PendingAnnualDaysAsync(employee.Id, from.Year, cancellationToken);
            if (workingDays > available)
                Refuse("type", $"Not enough Annual leave: {Math.Max(0, available.Value)} days available.");
        }

        if (errors.Count > 0) throw new LeaveRuleException(errors);

        return new ValidRequest(employee!, from, to, reason, workingDays, available);
    }
}
