namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record UpdateVehicleTypeCommand(
    int Id,
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
