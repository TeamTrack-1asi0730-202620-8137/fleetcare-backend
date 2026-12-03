namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;

/// <summary>
///     Upcoming / overdue maintenance with the data needed to organize it (US26 / US27).
/// </summary>
public record MaintenancePlanStatusResource(
    int Id,
    int VehicleId,
    int? RelatedIncidentId,
    string MaintenanceType,
    DateOnly? ScheduledDate,
    decimal? TargetMileage,
    decimal? CurrentMileage,
    string Status,
    string EffectiveStatus,
    bool OverdueByDate,
    bool OverdueByMileage,
    string? Notes
);
