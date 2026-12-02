namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record CreateWorkshopResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
