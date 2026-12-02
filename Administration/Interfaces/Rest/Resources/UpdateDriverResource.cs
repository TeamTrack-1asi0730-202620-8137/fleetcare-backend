namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record UpdateDriverResource(
    int FleetId,
    string FirstName,
    string LastName,
    string Email,
    bool Active,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
