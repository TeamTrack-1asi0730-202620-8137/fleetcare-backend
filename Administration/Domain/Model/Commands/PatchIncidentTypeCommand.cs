namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record PatchIncidentTypeCommand(
    int Id,
    string? Name,
    string? Detail,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
