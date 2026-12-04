namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

/// <summary>
///     Pending plans whose target date or target mileage was exceeded (US27).
/// </summary>
public record GetOverdueMaintenancePlansQuery(int? VehicleId = null, int? FleetId = null);
