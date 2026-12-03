namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

public record GetMaintenanceRecordByIdQuery(int Id, int? FleetId = null);
