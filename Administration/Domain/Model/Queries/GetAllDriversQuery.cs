namespace Fleet.Care.Platform.Administration.Domain.Model.Queries;

public record GetAllDriversQuery(int? FleetId, bool? Active);
