namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.ValueObjects;

/// <summary>
///     Severity levels of an incident (US16).
/// </summary>
public static class IncidentSeverity
{
    public const string Low = "low";
    public const string Medium = "medium";
    public const string High = "high";

    public static bool IsValid(string? severity)
    {
        return severity is Low or Medium or High;
    }
}