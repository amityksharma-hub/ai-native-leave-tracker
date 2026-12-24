using LeaveTracker.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LeaveTracker.Tests.TestSupport;

/// <summary>The real API on an in-memory SQLite database and a fixed clock.</summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public FixedTimeProvider Clock { get; } = new(2026, 3, 2);

    /// <summary>Stands in for the model, so no test can reach a real AI service.</summary>
    public ScriptedChatClient Chat { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<LeaveTrackerDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<LeaveTrackerDbContext>>();
            services.AddDbContext<LeaveTrackerDbContext>(options => options.UseSqlite(_connection));
            services.AddSingleton<TimeProvider>(Clock);
            services.RemoveAll<IChatClient>();
            services.AddSingleton<IChatClient>(Chat);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<LeaveTrackerDbContext>().Database.Migrate();
        return host;
    }

    /// <summary>Runs work against the database, for arranging and checking test data.</summary>
    public void WithDb(Action<LeaveTrackerDbContext> action)
    {
        using var scope = Services.CreateScope();
        action(scope.ServiceProvider.GetRequiredService<LeaveTrackerDbContext>());
    }

    public void Reset() => WithDb(db =>
    {
        db.LeaveRequests.ExecuteDelete();
        db.Employees.Where(e => e.ManagerId != null).ExecuteDelete();
        db.Employees.ExecuteDelete();
    });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
