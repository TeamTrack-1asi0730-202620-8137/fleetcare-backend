namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;

public record UpdateIncidentResource(
    int VehicleId,
    int IncidentTypeId,
    string? Severity,
    string Title,
    string Description,
    decimal? Latitude,
    decimal? Longitude,
    string? Address
);