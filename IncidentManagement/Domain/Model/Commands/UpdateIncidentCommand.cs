namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;

public record UpdateIncidentCommand(
    int Id,
    int VehicleId,
    int IncidentTypeId,
    string? Severity,
    string Title,
    string Description,
    decimal? Latitude,
    decimal? Longitude,
    string? Address,
    int? FleetId = null
);