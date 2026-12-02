namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record CreateIncidentTypeCommand(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
