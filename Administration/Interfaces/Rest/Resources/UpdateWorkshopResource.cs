namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record UpdateWorkshopResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
