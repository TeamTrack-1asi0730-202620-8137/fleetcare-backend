namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record PatchIncidentTypeResource(
    string? Name,
    string? Detail,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
