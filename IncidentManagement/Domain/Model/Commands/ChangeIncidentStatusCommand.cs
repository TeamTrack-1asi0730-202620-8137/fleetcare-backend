namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;

public record ChangeIncidentStatusCommand(int Id, string? Status, string? Resolution, int? FleetId = null);