using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveTracker.Api.Errors;

/// <summary>Turns every exception into ProblemDetails without leaking internal details.</summary>
public class ProblemDetailsExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            LeaveRuleException { Kind: RuleKind.Validation } rule => Validation(rule),
            LeaveRuleException rule => Problem(StatusFor(rule.Kind), rule.Message),
            DbUpdateConcurrencyException =>
                Problem(StatusCodes.Status409Conflict, "This request has already been decided."),
            _ => Problem(StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
        };

        httpContext.Response.StatusCode = problem.Status!.Value;
        // GetType() so that ValidationProblemDetails keeps its errors.
        await httpContext.Response.WriteAsJsonAsync(
            problem, problem.GetType(), options: null, "application/problem+json", cancellationToken);
        return true;
    }

    private static int StatusFor(RuleKind kind) => kind switch
    {
        RuleKind.NotFound => StatusCodes.Status404NotFound,
        RuleKind.Forbidden => StatusCodes.Status403Forbidden,
        RuleKind.Conflict => StatusCodes.Status409Conflict,
        RuleKind.Unavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status400BadRequest,
    };

    private static ProblemDetails Problem(int status, string detail) => new() { Status = status, Detail = detail };

    private static ProblemDetails Validation(LeaveRuleException rule) =>
        new ValidationProblemDetails(rule.Errors
            .GroupBy(e => e.Field)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
        };
}
