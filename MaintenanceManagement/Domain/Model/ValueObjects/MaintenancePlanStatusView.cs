using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

/// <summary>
///     A plan together with the current mileage of its vehicle and its resolved status (US26 / US27).
/// </summary>
public record MaintenancePlanStatusView(
    MaintenancePlan Plan,
    decimal? CurrentMileage,
    string EffectiveStatus,
    bool OverdueByDate,
    bool OverdueByMileage);
