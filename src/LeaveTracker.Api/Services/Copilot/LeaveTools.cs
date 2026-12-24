using System.Globalization;
using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using Microsoft.Extensions.AI;

namespace LeaveTracker.Api.Services.Copilot;

public record BalanceAnswer(int Year, int Allowance, int Approved, int Remaining, int Pending, int Available);

/// <summary>What the model is told about a draft attempt: the draft, or why it was refused.</summary>
public record DraftAnswer(
    bool Drafted, IReadOnlyList<string> Problems, LeaveDraftDto? Draft = null,
    string? From = null, string? To = null, string? Note = null);

/// <summary>
/// What the model may do, built per request. The employee is fixed here, so the model has no way
/// to name another one, and no tool writes anything.
/// </summary>
public class LeaveTools(
    int employeeId, IEmployeeService employees, IBalanceCalculator balances,
    ILeaveRequestService requests, TimeProvider time)
{
    /// <summary>The draft to offer for confirmation: the last attempt, if it passed every rule.</summary>
    public LeaveDraftDto? Draft { get; private set; }

    public IList<AITool> All() =>
    [
        AIFunctionFactory.Create(GetBalanceAsync, "get_leave_balance",
            "Gets the employee's Annual leave figures for a year. Remaining is what the page shows; " +
            "available also subtracts pending days and is what can still be requested."),
        AIFunctionFactory.Create(DraftAsync, "draft_leave_request",
            "Checks a leave request and shows the employee a draft to confirm. Saves nothing. " +
            "Dates are yyyy-MM-dd; type is Annual (the default) or Sick."),
    ];

    private async Task<BalanceAnswer> GetBalanceAsync(int? year = null, CancellationToken cancellationToken = default)
    {
        var wanted = year ?? time.GetLocalNow().Year;
        var allowance = (await employees.GetBalanceAsync(employeeId, cancellationToken)).Allowance;
        var approved = await balances.ApprovedAnnualDaysAsync(employeeId, wanted, cancellationToken);
        var pending = await balances.PendingAnnualDaysAsync(employeeId, wanted, cancellationToken);
        return new(wanted, allowance, approved, allowance - approved, pending, allowance - approved - pending);
    }

    private async Task<DraftAnswer> DraftAsync(
        string startDate, string endDate, string? type = null, string? reason = null,
        CancellationToken cancellationToken = default)
    {
        Draft = null;

        if (!TryDate(startDate, out var from) || !TryDate(endDate, out var to))
            return Refused("Give both dates as yyyy-MM-dd.");
        if (!TryType(type, out var leaveType))
            return Refused("The type must be Annual or Sick.");

        var trimmed = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        try
        {
            var check = await requests.CheckAsync(new CreateLeaveRequestDto
            {
                EmployeeId = employeeId, StartDate = from, EndDate = to, Type = leaveType, Reason = trimmed,
            }, cancellationToken);

            Draft = new(leaveType, from, to, trimmed, check.WorkingDays, check.AvailableAfter);
            return new(true, [], Draft, Spoken(from), Spoken(to),
                "Not saved yet. The employee must press Confirm.");
        }
        catch (LeaveRuleException rule)
        {
            return Refused([.. rule.Errors.Select(e => e.Message).DefaultIfEmpty(rule.Message)]);
        }
    }

    private static DraftAnswer Refused(params string[] problems) => new(false, problems);

    private static bool TryDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    private static bool TryType(string? text, out LeaveType type)
    {
        type = LeaveType.Annual;
        if (string.IsNullOrWhiteSpace(text)) return true;

        // Names only: Enum.TryParse would also accept numbers.
        var name = Enum.GetNames<LeaveType>()
            .FirstOrDefault(n => n.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase));
        return name is not null && Enum.TryParse(name, out type);
    }

    private static string Spoken(DateOnly date) =>
        date.ToString("dddd d MMMM yyyy", CultureInfo.InvariantCulture);
}
