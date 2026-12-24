using LeaveTracker.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Tests.TestSupport;

/// <summary>A migrated in-memory SQLite database that lives as long as this object.</summary>
public sealed class SqliteTestDb : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public SqliteTestDb()
    {
        _connection.Open();
        using var db = CreateContext();
        db.Database.Migrate();
    }

    public LeaveTrackerDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<LeaveTrackerDbContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}
