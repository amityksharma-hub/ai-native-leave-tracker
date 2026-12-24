using System.Text.Json;
using LeaveTracker.Api.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Tests.Unit;

public class ProblemDetailsExceptionHandlerTests
{
    private static async Task<(int Status, string? ContentType, string Body)> Handle(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var handled = await new ProblemDetailsExceptionHandler().TryHandleAsync(context, exception, default);

        Assert.True(handled);
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return (context.Response.StatusCode, context.Response.ContentType, body);
    }

    private static JsonElement Json(string body) => JsonDocument.Parse(body).RootElement;

    [Fact]
    public async Task Validation_errors_are_400_grouped_by_field()
    {
        var result = await Handle(new LeaveRuleException(
        [
            new RuleError("endDate", "End date cannot be before the start date."),
            new RuleError("startDate", "Leave cannot start in the past."),
        ]));

        Assert.Equal(400, result.Status);
        Assert.StartsWith("application/problem+json", result.ContentType);
        var errors = Json(result.Body).GetProperty("errors");
        Assert.Equal("End date cannot be before the start date.", errors.GetProperty("endDate")[0].GetString());
        Assert.Equal("Leave cannot start in the past.", errors.GetProperty("startDate")[0].GetString());
    }

    [Theory]
    [InlineData(RuleKind.NotFound, 404)]
    [InlineData(RuleKind.Forbidden, 403)]
    [InlineData(RuleKind.Conflict, 409)]
    public async Task Other_rule_errors_carry_their_message_as_detail(RuleKind kind, int status)
    {
        var result = await Handle(new LeaveRuleException(kind, "Clear message."));

        Assert.Equal(status, result.Status);
        Assert.Equal("Clear message.", Json(result.Body).GetProperty("detail").GetString());
    }

    [Fact]
    public async Task A_concurrent_decision_is_409()
    {
        var result = await Handle(new DbUpdateConcurrencyException("row changed"));

        Assert.Equal(409, result.Status);
        Assert.Equal("This request has already been decided.", Json(result.Body).GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Unexpected_errors_are_500_without_internal_details()
    {
        var result = await Handle(new InvalidOperationException("secret connection detail"));

        Assert.Equal(500, result.Status);
        Assert.Equal("An unexpected error occurred.", Json(result.Body).GetProperty("detail").GetString());
        Assert.DoesNotContain("secret", result.Body);
        Assert.DoesNotContain("InvalidOperationException", result.Body);
    }
}
