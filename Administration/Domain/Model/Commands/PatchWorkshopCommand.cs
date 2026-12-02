namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record PatchWorkshopCommand(
    int Id,
    string? Name,
    string? Detail,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
