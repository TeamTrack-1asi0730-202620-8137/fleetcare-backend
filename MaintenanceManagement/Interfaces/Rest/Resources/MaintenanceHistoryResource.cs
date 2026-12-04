namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;

/// <summary>
///     Maintenance history of a vehicle with date, mileage, type and cost of each intervention (US32).
/// </summary>
public record MaintenanceHistoryResource(
    int VehicleId,
    int Count,
    decimal TotalCost,
    IEnumerable<MaintenanceRecordResource> Records
);
