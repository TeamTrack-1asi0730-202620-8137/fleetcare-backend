namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal;

/// <summary>
///     Business date of the platform (Peru, UTC-5), so overdue and future-date rules do not depend on the server time zone.
/// </summary>
public static class MaintenanceClock
{
    private static readonly TimeSpan BusinessOffset = TimeSpan.FromHours(-5);

    public static DateOnly Today => DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(BusinessOffset).DateTime);
}
