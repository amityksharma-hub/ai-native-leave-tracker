using System.Text.Json.Serialization;
using LeaveTracker.Api.Data;
using LeaveTracker.Api.Errors;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

builder.Services.AddSingleton(TimeProvider.System);
// The check sits inside the callback so a test host can replace the database before it runs.
builder.Services.AddDbContext<LeaveTrackerDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LeaveTracker")
        ?? throw new InvalidOperationException("Connection string 'LeaveTracker' is not configured.")));

var app = builder.Build();

// The handler also replaces the developer exception page, so no stack trace ever reaches a client.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LeaveTrackerDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
}

app.MapControllers();

app.Run();

public partial class Program;
