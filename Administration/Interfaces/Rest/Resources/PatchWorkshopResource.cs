namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record PatchWorkshopResource(
    string? Name,
    string? Detail,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
