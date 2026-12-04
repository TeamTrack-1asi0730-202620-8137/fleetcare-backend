namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;

public record GetIncidentEvidenceByIdQuery(int Id, int? FleetId = null);