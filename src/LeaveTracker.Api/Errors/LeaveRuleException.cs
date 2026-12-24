namespace LeaveTracker.Api.Errors;

public enum RuleKind { Validation, NotFound, Forbidden, Conflict, Unavailable }

public record RuleError(string Field, string Message);

/// <summary>A broken business rule. The exception handler turns it into ProblemDetails.</summary>
public class LeaveRuleException : Exception
{
    public LeaveRuleException(RuleKind kind, string message, string? field = null) : base(message)
    {
        Kind = kind;
        Errors = field is null ? [] : [new RuleError(field, message)];
    }

    /// <summary>Several validation errors raised together.</summary>
    public LeaveRuleException(IReadOnlyList<RuleError> errors)
        : base(string.Join(" ", errors.Select(e => e.Message)))
    {
        Kind = RuleKind.Validation;
        Errors = errors;
    }

    public RuleKind Kind { get; }
    public IReadOnlyList<RuleError> Errors { get; }
}
