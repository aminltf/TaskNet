namespace TaskNet.Shared.Kernel.Exceptions;

public static class ErrorCodes
{
    public const string BadRequest = "bad_request";
    public const string ValidationFailed = "validation_failed";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string ConcurrencyConflict = "concurrency_conflict";
    public const string UpstreamFailed = "upstream_failed";
    public const string DomainRuleViolated = "domain_rule_violated";
    public const string Unexpected = "unexpected_error";
}
