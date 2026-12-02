using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;

public static class IncidentTypeAssemblers
{
    public static CreateIncidentTypeCommand ToCommand(CreateIncidentTypeResource resource)
    {
        return new CreateIncidentTypeCommand(
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static UpdateIncidentTypeCommand ToCommand(int id, UpdateIncidentTypeResource resource)
    {
        return new UpdateIncidentTypeCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static PatchIncidentTypeCommand ToCommand(int id, PatchIncidentTypeResource resource)
    {
        return new PatchIncidentTypeCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static IncidentTypeResource ToResource(IncidentType entity)
    {
        return new IncidentTypeResource(
            entity.Id,
            entity.Name,
            entity.Detail,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}
