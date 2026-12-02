namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record CreateWorkshopCommand(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
