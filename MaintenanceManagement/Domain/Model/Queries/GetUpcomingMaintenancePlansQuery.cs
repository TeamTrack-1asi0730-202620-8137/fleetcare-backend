namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

/// <summary>
///     Pending plans whose target date and mileage have not been exceeded yet (US26).
/// </summary>
public record GetUpcomingMaintenancePlansQuery(int? VehicleId = null, int? FleetId = null);
