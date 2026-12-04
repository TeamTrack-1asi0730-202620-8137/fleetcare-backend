using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;

public static class IncidentEvidenceAssemblers
{
    public static CreateIncidentEvidenceCommand ToCommand(CreateIncidentEvidenceResource resource, int? fleetId)
    {
        return new CreateIncidentEvidenceCommand(
            resource.IncidentId,
            resource.FileUrl,
            resource.Description,
            fleetId);
    }

    

    public static IncidentEvidenceResource ToResource(IncidentEvidence entity)
    {
        return new IncidentEvidenceResource(
            entity.Id,
            entity.IncidentId,
            entity.FileUrl,
            entity.Description,
            entity.CreatedAt);
    }
}