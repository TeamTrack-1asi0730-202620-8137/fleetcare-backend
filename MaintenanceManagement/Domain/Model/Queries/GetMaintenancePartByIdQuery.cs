namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

public record GetMaintenancePartByIdQuery(int Id, int? FleetId = null);
