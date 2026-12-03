namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

public record GetMaintenancePlanByIdQuery(int Id, int? FleetId = null);
