namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;

public record CreateIncidentCommand(
    int VehicleId,
    int ReportedByUserId,
    int? SourceInspectionId,
    int IncidentTypeId,
    string? Severity,
    string? Title,
    string? Description,
    decimal? Latitude,
    decimal? Longitude,
    string? Address,
    int? FleetId = null
);