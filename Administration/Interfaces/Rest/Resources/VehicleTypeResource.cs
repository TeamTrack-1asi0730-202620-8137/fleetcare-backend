namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record VehicleTypeResource(
    int Id,
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
