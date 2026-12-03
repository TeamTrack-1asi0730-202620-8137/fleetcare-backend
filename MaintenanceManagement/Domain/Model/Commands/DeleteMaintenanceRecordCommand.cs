namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;

public record DeleteMaintenanceRecordCommand(int Id, int? RequesterFleetId = null);
