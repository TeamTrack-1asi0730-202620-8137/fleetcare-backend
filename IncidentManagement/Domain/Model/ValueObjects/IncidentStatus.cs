namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.ValueObjects;

/// <summary>
///     Follow-up statuses of an incident (US21).
/// </summary>
public static class IncidentStatus
{
    public const string Reported = "reported";
    public const string UnderReview = "under_review";
    public const string Resolved = "resolved";

    public static bool IsValid(string? status)
    {
        return status is Reported or UnderReview or Resolved;
    }
}