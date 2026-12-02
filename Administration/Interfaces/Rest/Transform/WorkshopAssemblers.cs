using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;

public static class WorkshopAssemblers
{
    public static CreateWorkshopCommand ToCommand(CreateWorkshopResource resource)
    {
        return new CreateWorkshopCommand(
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static UpdateWorkshopCommand ToCommand(int id, UpdateWorkshopResource resource)
    {
        return new UpdateWorkshopCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static PatchWorkshopCommand ToCommand(int id, PatchWorkshopResource resource)
    {
        return new PatchWorkshopCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static WorkshopResource ToResource(Workshop entity)
    {
        return new WorkshopResource(
            entity.Id,
            entity.Name,
            entity.Detail,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}
