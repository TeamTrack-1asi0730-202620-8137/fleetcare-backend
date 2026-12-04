namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;

public record DeleteMaintenancePartCommand(int Id, int? RequesterFleetId = null);
