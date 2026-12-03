namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

public record GetAllMaintenancePartsQuery(int? MaintenanceRecordId = null, int? FleetId = null);
