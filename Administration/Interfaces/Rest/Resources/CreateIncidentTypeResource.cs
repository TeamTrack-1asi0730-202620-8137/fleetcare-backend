namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record CreateIncidentTypeResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
