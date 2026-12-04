namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;

public record CreateIncidentResource(
    int VehicleId,
    int IncidentTypeId,
    string? Severity,
    string Title,
    string Description,
    decimal? Latitude,
    decimal? Longitude,
    string? Address,
    int? SourceInspectionId
);