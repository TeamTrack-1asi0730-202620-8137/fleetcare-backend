namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;

public record GetIncidentByIdQuery(int Id, int? FleetId = null);