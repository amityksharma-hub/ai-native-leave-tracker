namespace LeaveTracker.Api.Domain;

public static class WorkingDays
{
    /// <summary>Monday to Friday from start to end, both inclusive.</summary>
    public static int Count(DateOnly start, DateOnly end)
    {
        var days = 0;
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) days++;
        }
        return days;
    }
}
