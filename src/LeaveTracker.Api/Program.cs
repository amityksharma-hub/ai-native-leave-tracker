using System.Text.Json.Serialization;
using LeaveTracker.Api.Data;
using LeaveTracker.Api.Errors;
using LeaveTracker.Api.Services;
using LeaveTracker.Api.Services.Copilot;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
    {
        // Parser messages name internal types, so clients get a generic one instead.
        options.AllowInputFormatterExceptionMessages = false;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

builder.Services.AddSingleton(TimeProvider.System);
// The check sits inside the callback so a test host can replace the database before it runs.
builder.Services.AddDbContext<LeaveTrackerDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LeaveTracker")
        ?? throw new InvalidOperationException("Connection string 'LeaveTracker' is not configured.")));
builder.Services.AddScoped<IBalanceCalculator, BalanceCalculator>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();
builder.Services.AddScoped<IApprovalService, ApprovalService>();
builder.Services.AddSingleton(sp => CopilotChatClient.Create(sp.GetRequiredService<IConfiguration>()));
builder.Services.AddSingleton(new CopilotOptions());
builder.Services.AddScoped<ICopilotService, CopilotService>();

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
