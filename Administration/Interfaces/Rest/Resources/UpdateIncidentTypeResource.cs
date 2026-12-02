namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record UpdateIncidentTypeResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
