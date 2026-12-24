namespace LeaveTracker.Tests.TestSupport;

/// <summary>A clock the test controls. Local time is UTC.</summary>
public class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public FixedTimeProvider(int year, int month, int day)
        : this(new DateTimeOffset(year, month, day, 9, 0, 0, TimeSpan.Zero)) { }

    public override DateTimeOffset GetUtcNow() => Now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
