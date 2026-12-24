using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;
using LeaveTracker.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Tests.Unit;

public sealed class DbSeederTests : IDisposable
{
    private readonly SqliteTestDb _testDb = new();

    public void Dispose() => _testDb.Dispose();

    private LeaveTrackerDbContext Seeded(int year, int month, int day)
    {
        var db = _testDb.CreateContext();
        DbSeeder.Seed(db, new FixedTimeProvider(year, month, day));
        return db;
    }

    [Fact]
    public void Creates_one_manager_with_four_reports_and_five_requests()
    {
        using var db = Seeded(2026, 3, 2);

        var manager = Assert.Single(db.Employees.Where(e => e.ManagerId == null).ToList());
        Assert.Equal("Maria Manager", manager.Name);
        Assert.Equal(["Alice", "Bob", "Chen", "Dana"],
            db.Employees.Where(e => e.ManagerId == manager.Id).Select(e => e.Name).Order().ToList());
        Assert.Equal(5, db.LeaveRequests.Count());
    }

    [Theory]
    [InlineData(2026, 3, 2, "2026-03-09")]   // a Monday: "next Monday" is a week later
    [InlineData(2026, 12, 23, "2027-01-04")] // would cross the year end
    [InlineData(2026, 12, 30, "2027-01-04")] // next Monday is already next year
    public void Keeps_every_request_in_one_year_starting_at_the_expected_Monday(
        int year, int month, int day, string expectedMonday)
    {
        using var db = Seeded(year, month, day);

        var requests = db.LeaveRequests.ToList();
        var first = DateOnly.Parse(expectedMonday);
        Assert.Equal(first, requests.Min(r => r.StartDate));
        Assert.All(requests, r =>
        {
            Assert.Equal(first.Year, r.StartDate.Year);
            Assert.Equal(first.Year, r.EndDate.Year);
        });
    }

    [Fact]
    public void Chens_pending_request_overlaps_two_teammates_approved_leave()
    {
        using var db = Seeded(2026, 3, 2);

        var chen = db.LeaveRequests.Include(r => r.Employee).Single(r => r.Employee!.Name == "Chen");
        var overlapping = db.LeaveRequests
            .Where(r => r.EmployeeId != chen.EmployeeId && r.Status == LeaveStatus.Approved
                && r.StartDate <= chen.EndDate && r.EndDate >= chen.StartDate)
            .Select(r => r.EmployeeId).Distinct().Count();

        Assert.Equal(LeaveStatus.Pending, chen.Status);
        Assert.Equal(2, overlapping);
    }

    [Fact]
    public void Seeding_twice_adds_nothing()
    {
        using var db = Seeded(2026, 3, 2);
        DbSeeder.Seed(db, new FixedTimeProvider(2026, 3, 2));

        Assert.Equal(5, db.Employees.Count());
        Assert.Equal(5, db.LeaveRequests.Count());
    }
}
