namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

public record PatchVehicleTypeResource(
    string? Name,
    string? Detail,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
