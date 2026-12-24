using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using LeaveTracker.Api.Services;
using LeaveTracker.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Tests.Unit;

public class ApprovalServiceTests : ServiceTestBase
{
    private ApprovalService Service(IBalanceCalculator? balances = null)
    {
        var db = NewContext();
        return new(db, balances ?? new BalanceCalculator(db), Clock);
    }

    private LeaveRequest Pending(string start, string end, int days, Employee? who = null,
        LeaveType type = LeaveType.Annual) => Db.AddRequest(who ?? Alice, D(start), D(end), days, type);

    private LeaveRequest Approved(string start, string end, int days, Employee? who = null) =>
        Db.AddRequest(who ?? Alice, D(start), D(end), days, status: LeaveStatus.Approved);

    private async Task<LeaveRuleException> Refused(Func<Task> action, RuleKind kind)
    {
        var error = await Assert.ThrowsAsync<LeaveRuleException>(action);
        Assert.Equal(kind, error.Kind);
        return error;
    }

    private LeaveRequest Stored(LeaveRequest request) => NewContext().LeaveRequests.Single(r => r.Id == request.Id);

    [Fact]
    public async Task Lists_direct_reports_pending_requests_oldest_first()
    {
        var other = Db.AddManager("Other Manager");
        var stranger = Db.AddEmployee(other, "Zed");
        var newer = Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-06"), 1,
            createdAt: new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        var older = Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-04"), 1,
            createdAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Pending("2026-04-06", "2026-04-06", 1, stranger);
        Approved("2026-06-01", "2026-06-02", 2);

        var list = await Service().GetPendingAsync(Manager.Id);

        Assert.Equal([older.Id, newer.Id], list.Select(r => r.Id));
        Assert.All(list, r => Assert.Equal((16, "Alice"), (r.RemainingBalance, r.EmployeeName)));
    }

    [Fact]
    public async Task Shows_the_balance_for_the_requests_own_year()
    {
        Approved("2026-04-06", "2026-04-10", 5);
        Approved("2027-04-05", "2027-04-06", 2);
        Pending("2027-03-01", "2027-03-01", 1);

        Assert.Equal(16, Assert.Single(await Service().GetPendingAsync(Manager.Id)).RemainingBalance);
    }

    [Fact]
    public async Task Counts_each_teammate_with_overlapping_approved_leave_once()
    {
        var bob = Db.AddEmployee(Manager, "Bob");
        var chen = Db.AddEmployee(Manager, "Chen");
        var dana = Db.AddEmployee(Manager, "Dana");
        var stranger = Db.AddEmployee(Db.AddManager("Other Manager"), "Zed");
        Approved("2026-04-06", "2026-04-06", 1, bob);
        Approved("2026-04-08", "2026-04-08", 1, bob);
        Approved("2026-04-07", "2026-04-10", 4, chen);
        Approved("2026-04-06", "2026-04-10", 5, stranger);
        Approved("2026-05-04", "2026-05-04", 1, dana);       // no overlap
        Pending("2026-04-06", "2026-04-10", 5, dana);        // pending does not count
        var mine = Pending("2026-04-06", "2026-04-10", 5);

        var row = (await Service().GetPendingAsync(Manager.Id)).Single(r => r.Id == mine.Id);

        Assert.Equal(2, row.TeamMembersOff);
    }

    [Fact]
    public async Task An_unknown_manager_is_not_found_and_a_person_without_reports_has_nothing()
    {
        await Refused(() => Service().GetPendingAsync(999), RuleKind.NotFound);
        Assert.Empty(await Service().GetPendingAsync(Alice.Id));
    }

    [Fact]
    public async Task Approving_sets_status_and_time_and_uses_up_balance()
    {
        var request = Pending("2026-04-06", "2026-04-08", 3);

        var result = await Service().ApproveAsync(request.Id, Manager.Id);

        Assert.Equal((LeaveStatus.Approved, (DateTime?)Clock.Now.UtcDateTime), (result.Status, result.DecidedAt));
        Assert.Equal(3, await new BalanceCalculator(NewContext()).ApprovedAnnualDaysAsync(Alice.Id, 2026));
    }

    [Fact]
    public async Task Approval_is_blocked_when_approved_days_leave_too_little()
    {
        Approved("2026-04-06", "2026-04-24", 15);
        var request = Pending("2026-05-04", "2026-05-08", 5);

        var error = await Refused(() => Service().ApproveAsync(request.Id, Manager.Id), RuleKind.Conflict);

        Assert.Equal("Not enough Annual leave to approve: 3 days remaining.", error.Message);
        Assert.Equal(LeaveStatus.Pending, Stored(request).Status);
    }

    [Fact]
    public async Task Other_pending_days_are_ignored_and_sick_leave_skips_the_check()
    {
        Pending("2026-06-01", "2026-06-24", 18);
        var annual = Pending("2026-05-04", "2026-05-08", 5);
        Approved("2026-07-06", "2026-07-29", 18);
        var sick = Pending("2026-08-03", "2026-08-07", 5, type: LeaveType.Sick);

        Assert.Equal(LeaveStatus.Approved, (await Service().ApproveAsync(sick.Id, Manager.Id)).Status);
        await Refused(() => Service().ApproveAsync(annual.Id, Manager.Id), RuleKind.Conflict);
    }

    [Fact]
    public async Task A_request_whose_start_has_passed_can_still_be_approved()
    {
        var request = Pending("2026-02-02", "2026-02-02", 1);

        Assert.Equal(LeaveStatus.Approved, (await Service().ApproveAsync(request.Id, Manager.Id)).Status);
    }

    [Fact]
    public async Task Rejecting_stores_the_trimmed_comment()
    {
        var request = Pending("2026-04-06", "2026-04-06", 1);

        var result = await Service().RejectAsync(request.Id, Manager.Id, "  Release week ");

        Assert.Equal((LeaveStatus.Rejected, "Release week"), (result.Status, result.ManagerComment));
        Assert.Equal(Clock.Now.UtcDateTime, result.DecidedAt);
    }

    [Theory]
    [InlineData(null, "A comment is required to reject a request.")]
    [InlineData("   ", "A comment is required to reject a request.")]
    [InlineData("LONG", "Comment must be 200 characters or fewer.")]
    public async Task Refuses_a_bad_comment(string? comment, string message)
    {
        var request = Pending("2026-04-06", "2026-04-06", 1);
        var text = comment == "LONG" ? new string('x', 201) : comment;

        var error = await Refused(() => Service().RejectAsync(request.Id, Manager.Id, text), RuleKind.Validation);

        Assert.Equal(new RuleError("comment", message), Assert.Single(error.Errors));
        Assert.Equal(LeaveStatus.Pending, Stored(request).Status);
    }

    [Fact]
    public async Task Guards_run_in_order_not_found_then_manager_then_status()
    {
        var decided = Approved("2026-04-06", "2026-04-06", 1);

        await Refused(() => Service().ApproveAsync(999, Manager.Id), RuleKind.NotFound);
        await Refused(() => Service().ApproveAsync(decided.Id, Alice.Id), RuleKind.Forbidden);
        await Refused(() => Service().ApproveAsync(decided.Id, Manager.Id), RuleKind.Conflict);
        var error = await Refused(() => Service().RejectAsync(decided.Id, Manager.Id, null), RuleKind.Conflict);
        Assert.Equal("This request has already been decided.", error.Message);
    }

    [Fact]
    public async Task A_decision_made_on_stale_data_is_rejected_by_the_database()
    {
        var request = Pending("2026-04-06", "2026-04-06", 1);
        var stale = NewContext();
        stale.LeaveRequests.Include(r => r.Employee).Single(r => r.Id == request.Id); // read before the other decision
        await Service().ApproveAsync(request.Id, Manager.Id);

        var late = new ApprovalService(stale, new BalanceCalculator(stale), Clock);

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => late.RejectAsync(request.Id, Manager.Id, "Too late"));
    }

    [Fact]
    public async Task Two_approvals_at_once_cannot_overdraw_the_balance()
    {
        var first = Pending("2026-04-06", "2026-04-17", 10);
        var second = Pending("2026-05-04", "2026-05-15", 10);
        var slow = new SlowBalances(() => new BalanceCalculator(NewContext()));

        var attempts = new[]
        {
            Service(slow).ApproveAsync(first.Id, Manager.Id),
            Service(slow).ApproveAsync(second.Id, Manager.Id),
        };
        await Refused(() => Task.WhenAll(attempts), RuleKind.Conflict);

        Assert.Equal(1, NewContext().LeaveRequests.Count(r => r.Status == LeaveStatus.Approved));
    }
}
