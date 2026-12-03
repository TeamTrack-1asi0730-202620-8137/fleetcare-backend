namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;

public record DeleteMaintenancePlanCommand(int Id, int? RequesterFleetId = null);
