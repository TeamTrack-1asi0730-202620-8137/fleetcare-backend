namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record UpdateDriverCommand(
    int Id,
    int FleetId,
    string FirstName,
    string LastName,
    string Email,
    bool Active,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
