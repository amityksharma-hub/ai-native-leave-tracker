using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Errors;
using LeaveTracker.Api.Services;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Unit;

public class EmployeeServiceTests : ServiceTestBase
{
    private EmployeeService Service()
    {
        var db = NewContext();
        return new(db, new BalanceCalculator(db), Clock);
    }

    [Fact]
    public async Task Lists_everyone_by_name_and_marks_the_manager()
    {
        var people = await Service().GetAllAsync();

        Assert.Equal(["Alice", "Maria Manager"], people.Select(p => p.Name));
        Assert.Equal([false, true], people.Select(p => p.IsManager));
    }

    [Fact]
    public async Task Balance_is_allowance_minus_approved_annual_days_this_year_only()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-10"), 5, status: LeaveStatus.Approved);
        Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-05"), 2, status: LeaveStatus.Pending);
        Db.AddRequest(Alice, D("2027-03-01"), D("2027-03-04"), 4, status: LeaveStatus.Approved);

        var balance = await Service().GetBalanceAsync(Alice.Id);

        Assert.Equal((2026, 18, 5, 13), (balance.Year, balance.Allowance, balance.ApprovedDays, balance.Remaining));
    }

    [Fact]
    public async Task An_unknown_employee_is_not_found()
    {
        var error = await Assert.ThrowsAsync<LeaveRuleException>(() => Service().GetBalanceAsync(999));

        Assert.Equal(RuleKind.NotFound, error.Kind);
    }
}
