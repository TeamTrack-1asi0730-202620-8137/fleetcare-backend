namespace Fleet.Care.Platform.Administration.Domain.Model.Commands;

public record PatchDriverCommand(
    int Id,
    int? FleetId,
    string? FirstName,
    string? LastName,
    string? Email,
    bool? Active,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt
);
