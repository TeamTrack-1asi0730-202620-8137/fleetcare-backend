namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record CreateVehicleTypeResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
