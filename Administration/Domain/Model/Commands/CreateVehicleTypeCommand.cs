namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record CreateVehicleTypeCommand(
    string Name,
    string? Detail,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
