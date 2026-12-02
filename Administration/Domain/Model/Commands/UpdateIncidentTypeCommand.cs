namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record UpdateIncidentTypeCommand(
    int Id,
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
