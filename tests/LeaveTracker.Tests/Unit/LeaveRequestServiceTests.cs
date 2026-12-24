using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using LeaveTracker.Api.Services;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Unit;

public class LeaveRequestServiceTests : ServiceTestBase
{
    private CreateLeaveRequestDto Ask(string start, string end, LeaveType type = LeaveType.Annual,
        string? reason = null, int? employeeId = null) => new()
    {
        EmployeeId = employeeId ?? Alice.Id,
        StartDate = D(start),
        EndDate = D(end),
        Type = type,
        Reason = reason,
    };

    private async Task<LeaveRuleException> Refused(CreateLeaveRequestDto request)
    {
        var error = await Assert.ThrowsAsync<LeaveRuleException>(() => Requests().SubmitAsync(request));
        Assert.Equal(RuleKind.Validation, error.Kind);
        return error;
    }

    [Theory]
    [InlineData("2026-03-09", "2026-03-13", 5)]
    [InlineData("2026-03-13", "2026-03-16", 2)]
    [InlineData("2026-03-02", "2026-03-02", 1)] // starting today is allowed
    public async Task A_valid_request_is_saved_as_pending(string start, string end, int days)
    {
        var saved = await Requests().SubmitAsync(Ask(start, end, reason: "Trip"));

        Assert.Equal((LeaveStatus.Pending, days, "Alice"), (saved.Status, saved.WorkingDays, saved.EmployeeName));
        Assert.Equal(Clock.Now.UtcDateTime, saved.CreatedAt);
        Assert.Equal(1, NewContext().LeaveRequests.Count());
    }

    [Theory]
    [InlineData("2026-03-14", "2026-03-15", "dates", "The selected dates contain no working days.")]
    [InlineData("2026-03-13", "2026-03-09", "endDate", "End date cannot be before the start date.")]
    [InlineData("2026-02-27", "2026-03-03", "startDate", "Leave cannot start in the past.")]
    [InlineData("2026-12-29", "2027-01-02", "dates", "A request cannot span two calendar years.")]
    public async Task Refuses_bad_dates(string start, string end, string field, string message)
    {
        var error = await Refused(Ask(start, end));

        Assert.Equal(new RuleError(field, message), Assert.Single(error.Errors));
    }

    [Fact]
    public async Task Refuses_a_reason_over_200_characters()
    {
        var error = await Refused(Ask("2026-03-09", "2026-03-09", reason: new string('x', 201)));

        Assert.Equal("reason", Assert.Single(error.Errors).Field);
    }

    [Fact]
    public async Task Returns_all_shape_errors_together_and_skips_overlap_and_balance()
    {
        Db.AddRequest(Alice, D("2026-02-02"), D("2026-02-06"), 5);

        var error = await Refused(Ask("2026-02-02", "2026-02-06", reason: new string('x', 201)));

        Assert.Equal(["startDate", "reason"], error.Errors.Select(e => e.Field));
    }

    [Fact]
    public async Task Refuses_a_manager_and_an_unknown_employee()
    {
        foreach (var id in new[] { Manager.Id, 999 })
        {
            var error = await Refused(Ask("2026-03-09", "2026-03-09", employeeId: id));

            Assert.Equal("employeeId", Assert.Single(error.Errors).Field);
        }
    }

    [Theory]
    [InlineData(LeaveStatus.Pending)]
    [InlineData(LeaveStatus.Approved)]
    public async Task Refuses_an_overlap_with_own_live_request(LeaveStatus status)
    {
        Db.AddRequest(Alice, D("2026-03-10"), D("2026-03-12"), 3, status: status);

        var error = await Refused(Ask("2026-03-12", "2026-03-13"));

        Assert.Equal("These dates overlap one of your pending or approved requests.", Assert.Single(error.Errors).Message);
    }

    [Fact]
    public async Task Touching_ranges_and_rejected_requests_do_not_overlap()
    {
        Db.AddRequest(Alice, D("2026-03-09"), D("2026-03-10"), 2);
        Db.AddRequest(Alice, D("2026-03-11"), D("2026-03-13"), 3, status: LeaveStatus.Rejected);

        var saved = await Requests().SubmitAsync(Ask("2026-03-11", "2026-03-13"));

        Assert.Equal(3, saved.WorkingDays);
    }

    [Fact]
    public async Task Pending_days_count_against_an_annual_request()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-17"), 10, status: LeaveStatus.Approved);
        Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-08"), 5);

        var error = await Refused(Ask("2026-03-09", "2026-03-12"));

        Assert.Equal(new RuleError("type", "Not enough Annual leave: 3 days available."), Assert.Single(error.Errors));
        Assert.Equal(3, (await Requests().SubmitAsync(Ask("2026-03-09", "2026-03-11"))).WorkingDays);
    }

    [Fact]
    public async Task Sick_leave_has_no_limit()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-29"), 18, status: LeaveStatus.Approved);

        var saved = await Requests().SubmitAsync(Ask("2026-03-09", "2026-03-20", LeaveType.Sick));

        Assert.Equal(10, saved.WorkingDays);
    }

    [Fact]
    public async Task Next_year_uses_that_years_allowance()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-29"), 18, status: LeaveStatus.Approved);

        var saved = await Requests().SubmitAsync(Ask("2027-03-01", "2027-03-05"));

        Assert.Equal(5, saved.WorkingDays);
    }

    [Fact]
    public async Task Two_submits_at_once_create_only_one_request()
    {
        var slow = new SlowBalances(() => new BalanceCalculator(NewContext()));
        var request = Ask("2026-03-09", "2026-03-10");

        var attempts = new[] { Requests(slow).SubmitAsync(request), Requests(slow).SubmitAsync(request) };
        var refused = await Assert.ThrowsAsync<LeaveRuleException>(() => Task.WhenAll(attempts));

        Assert.Equal("dates", Assert.Single(refused.Errors).Field);
        Assert.Equal(1, NewContext().LeaveRequests.Count());
    }

    [Fact]
    public async Task Lists_own_requests_newest_first_with_the_managers_comment()
    {
        var older = Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-04"), 1, status: LeaveStatus.Rejected,
            createdAt: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        older.ManagerComment = "Release week";
        Db.SaveChanges();
        var newer = Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-06"), 1,
            createdAt: new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));

        var list = await Requests().ListForEmployeeAsync(Alice.Id);

        Assert.Equal([newer.Id, older.Id], list.Select(r => r.Id));
        Assert.Equal("Release week", list[1].ManagerComment);
    }

    /// <summary>Pauses between the overlap check and the save, so a missing lock shows up.</summary>
    private sealed class SlowBalances(Func<IBalanceCalculator> inner) : IBalanceCalculator
    {
        private int _calls;

        public async Task<int> ApprovedAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default)
        {
            // Different pauses keep the two saves apart on the shared test connection.
            await Task.Delay(Interlocked.Increment(ref _calls) == 1 ? 100 : 300, cancellationToken);
            return await inner().ApprovedAnnualDaysAsync(employeeId, year, cancellationToken);
        }

        public Task<int> PendingAnnualDaysAsync(int employeeId, int year, CancellationToken cancellationToken = default) =>
            inner().PendingAnnualDaysAsync(employeeId, year, cancellationToken);
    }
}
