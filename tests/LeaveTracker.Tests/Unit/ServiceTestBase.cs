using LeaveTracker.Api.Data;
using LeaveTracker.Api.Domain;
using LeaveTracker.Api.Services;
using LeaveTracker.Tests.TestSupport;

namespace LeaveTracker.Tests.Unit;

/// <summary>A manager with one report on a fresh database. Today is Monday 2 March 2026.</summary>
public abstract class ServiceTestBase : IDisposable
{
    private readonly SqliteTestDb _testDb = new();
    private readonly List<LeaveTrackerDbContext> _contexts = [];

    protected ServiceTestBase()
    {
        Db = NewContext();
        Manager = Db.AddManager();
        Alice = Db.AddEmployee(Manager, "Alice");
    }

    protected LeaveTrackerDbContext Db { get; }
    protected Employee Manager { get; }
    protected Employee Alice { get; }
    protected FixedTimeProvider Clock { get; } = new(2026, 3, 2);

    protected LeaveTrackerDbContext NewContext()
    {
        var context = _testDb.CreateContext();
        _contexts.Add(context);
        return context;
    }

    protected LeaveRequestService Requests(IBalanceCalculator? balances = null)
    {
        var db = NewContext();
        return new(db, balances ?? new BalanceCalculator(db), Clock);
    }

    protected static DateOnly D(string date) => DateOnly.Parse(date);

    public void Dispose()
    {
        _contexts.ForEach(c => c.Dispose());
        _testDb.Dispose();
    }
}
