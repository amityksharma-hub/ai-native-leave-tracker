using LeaveTracker.Api.Domain;

namespace LeaveTracker.Api.Data;

/// <summary>Demo data (data-model.md "Seed data"). All requests fall in one calendar year.</summary>
public static class DbSeeder
{
    private const int LastOffset = 22;

    public static void Seed(LeaveTrackerDbContext db, TimeProvider time)
    {
        if (db.Employees.Any()) return;

        var maria = new Employee { Name = "Maria Manager" };
        db.Employees.Add(maria);
        db.SaveChanges(); // the manager gets the first id

        var alice = new Employee { Name = "Alice", Manager = maria };
        var bob = new Employee { Name = "Bob", Manager = maria };
        var chen = new Employee { Name = "Chen", Manager = maria };
        var dana = new Employee { Name = "Dana", Manager = maria };
        db.Employees.AddRange(alice, bob, chen, dana);
        db.SaveChanges();

        var monday = FirstSeedMonday(DateOnly.FromDateTime(time.GetLocalNow().DateTime));
        var now = time.GetUtcNow().UtcDateTime;

        db.LeaveRequests.AddRange(
            Request(alice, 0, 4, 5, LeaveStatus.Approved, 5),
            Request(bob, 1, 2, 2, LeaveStatus.Approved, 4),
            Request(bob, 14, 15, 2, LeaveStatus.Rejected, 3, "Release week"),
            Request(chen, 0, 3, 4, LeaveStatus.Pending, 2),
            Request(dana, 21, LastOffset, 2, LeaveStatus.Pending, 1));
        db.SaveChanges();

        LeaveRequest Request(Employee employee, int from, int to, int workingDays,
            LeaveStatus status, int minutesAgo, string? comment = null) => new()
        {
            Employee = employee,
            StartDate = monday.AddDays(from),
            EndDate = monday.AddDays(to),
            Type = LeaveType.Annual,
            WorkingDays = workingDays,
            Status = status,
            ManagerComment = comment,
            CreatedAt = now.AddMinutes(-minutesAgo),
            DecidedAt = status == LeaveStatus.Pending ? null : now,
        };
    }

    /// <summary>Next Monday, moved to next year if the seeded dates would straddle the year end.</summary>
    private static DateOnly FirstSeedMonday(DateOnly today)
    {
        var monday = NextMonday(today);
        return monday.AddDays(LastOffset).Year == monday.Year
            ? monday
            : NextMonday(new DateOnly(monday.Year, 12, 31)); // first Monday of next year
    }

    private static DateOnly NextMonday(DateOnly after)
    {
        var days = ((int)DayOfWeek.Monday - (int)after.DayOfWeek + 7) % 7;
        return after.AddDays(days == 0 ? 7 : days);
    }
}
