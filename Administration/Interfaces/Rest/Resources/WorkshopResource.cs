namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record WorkshopResource(
    int Id,
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
