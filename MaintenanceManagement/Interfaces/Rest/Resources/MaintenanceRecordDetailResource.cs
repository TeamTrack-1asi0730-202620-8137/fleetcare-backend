namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;

/// <summary>
///     Works, parts, notes and costs of a performed maintenance (US33).
/// </summary>
public record MaintenanceRecordDetailResource(
    int Id,
    int? MaintenancePlanId,
    int VehicleId,
    string MaintenanceType,
    DateOnly PerformedDate,
    decimal Mileage,
    string WorkDescription,
    string? Notes,
    IEnumerable<MaintenancePartResource> Parts,
    decimal PartsCost,
    decimal OtherCosts,
    decimal TotalCost,
    DateTimeOffset CreatedAt
);
