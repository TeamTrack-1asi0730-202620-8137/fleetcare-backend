namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;

public record GetAllIncidentEvidencesQuery(int? IncidentId = null, int? FleedId = null);