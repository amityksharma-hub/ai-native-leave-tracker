using LeaveTracker.Api.Domain;

namespace LeaveTracker.Tests.Unit;

public class WorkingDaysTests
{
    [Theory]
    [InlineData("2026-03-09", "2026-03-13", 5)]  // Monday to Friday
    [InlineData("2026-03-13", "2026-03-16", 2)]  // Friday to Monday
    [InlineData("2026-03-14", "2026-03-15", 0)]  // weekend
    [InlineData("2026-03-11", "2026-03-11", 1)]  // one weekday
    [InlineData("2026-03-09", "2026-03-20", 10)] // two weeks
    public void Counts_Monday_to_Friday_inclusive(string start, string end, int expected) =>
        Assert.Equal(expected, WorkingDays.Count(DateOnly.Parse(start), DateOnly.Parse(end)));
}
