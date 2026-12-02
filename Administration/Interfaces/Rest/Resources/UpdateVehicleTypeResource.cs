namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record UpdateVehicleTypeResource(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
