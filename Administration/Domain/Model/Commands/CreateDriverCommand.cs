namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record CreateDriverCommand(
    int FleetId,
    string FirstName,
    string LastName,
    string Email,
    bool Active,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
