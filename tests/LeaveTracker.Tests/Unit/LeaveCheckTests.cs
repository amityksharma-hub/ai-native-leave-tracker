using LeaveTracker.Api.Contracts;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Unit;

public class LeaveCheckTests : ServiceTestBase
{
    private CreateLeaveRequestDto Ask(string start, string end, LeaveType type = LeaveType.Annual) => new()
    {
        EmployeeId = Alice.Id, StartDate = D(start), EndDate = D(end), Type = type,
    };

    [Fact]
    public async Task Returns_the_cost_and_what_is_left_and_saves_nothing()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-10"), 5, status: LeaveStatus.Approved);
        Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-05"), 2);

        var check = await Requests().CheckAsync(Ask("2026-03-13", "2026-03-16"));

        Assert.Equal(new LeaveCheckDto(2, 9), check); // 18 - 5 approved - 2 pending - 2
        Assert.Equal(2, NewContext().LeaveRequests.Count());
    }

    [Fact]
    public async Task Sick_leave_has_no_figure_for_what_is_left()
    {
        var check = await Requests().CheckAsync(Ask("2026-03-09", "2026-03-10", LeaveType.Sick));

        Assert.Equal(new LeaveCheckDto(2, null), check);
    }

    [Theory]
    [InlineData("2026-03-14", "2026-03-15", "dates")]     // weekend only
    [InlineData("2026-02-27", "2026-03-03", "startDate")] // past
    [InlineData("2026-03-09", "2026-04-30", "type")]      // over the balance
    public async Task Refuses_what_submit_would_refuse_with_the_same_message(string start, string end, string field)
    {
        var check = await Assert.ThrowsAsync<LeaveRuleException>(() => Requests().CheckAsync(Ask(start, end)));
        var submit = await Assert.ThrowsAsync<LeaveRuleException>(() => Requests().SubmitAsync(Ask(start, end)));

        Assert.Equal(field, Assert.Single(check.Errors).Field);
        Assert.Equal(submit.Errors, check.Errors);
    }
}
