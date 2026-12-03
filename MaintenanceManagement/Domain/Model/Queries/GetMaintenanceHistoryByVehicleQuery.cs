namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

/// <summary>
///     Performed maintenances of one vehicle, newest first (US32).
/// </summary>
public record GetMaintenanceHistoryByVehicleQuery(int VehicleId, int? FleetId = null);
