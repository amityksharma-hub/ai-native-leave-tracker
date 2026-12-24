using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Services;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Unit;

public class BalanceCalculatorTests : ServiceTestBase
{
    [Fact]
    public async Task Sums_annual_days_by_status_for_the_year_the_request_starts_in()
    {
        Db.AddRequest(Alice, D("2026-04-06"), D("2026-04-08"), 3, status: LeaveStatus.Approved);
        Db.AddRequest(Alice, D("2026-05-04"), D("2026-05-05"), 2, status: LeaveStatus.Pending);
        Db.AddRequest(Alice, D("2026-06-01"), D("2026-06-05"), 5, LeaveType.Sick, LeaveStatus.Approved);
        Db.AddRequest(Alice, D("2026-07-06"), D("2026-07-07"), 2, status: LeaveStatus.Rejected);
        Db.AddRequest(Alice, D("2027-03-01"), D("2027-03-04"), 4, status: LeaveStatus.Approved);
        var calculator = new BalanceCalculator(NewContext());

        Assert.Equal(3, await calculator.ApprovedAnnualDaysAsync(Alice.Id, 2026));
        Assert.Equal(2, await calculator.PendingAnnualDaysAsync(Alice.Id, 2026));
        Assert.Equal(4, await calculator.ApprovedAnnualDaysAsync(Alice.Id, 2027));
        Assert.Equal(0, await calculator.PendingAnnualDaysAsync(Alice.Id, 2027));
    }
}
