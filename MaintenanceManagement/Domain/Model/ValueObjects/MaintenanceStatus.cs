namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

/// <summary>
///     Lifecycle states of a maintenance plan.
/// </summary>
/// <remarks>
///     "overdue" is not stored: it is resolved at query time from the target date or mileage (US27).
/// </remarks>
public static class MaintenanceStatus
{
    public const string Upcoming = "upcoming";
    public const string Overdue = "overdue";
    public const string Completed = "completed";

    // "overdue" is still accepted because older data stored it explicitly.
    private static readonly string[] Stored = [Upcoming, Overdue, Completed];

    public static bool IsValid(string? status)
    {
        return status is not null && Stored.Contains(status.Trim().ToLowerInvariant());
    }

    public static string Normalize(string? status)
    {
        return string.IsNullOrWhiteSpace(status) ? Upcoming : status.Trim().ToLowerInvariant();
    }
}
