using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;

public static class DriverAssemblers
{
    public static CreateDriverCommand ToCommand(CreateDriverResource resource)
    {
        return new CreateDriverCommand(
            resource.FleetId,
            resource.FirstName,
            resource.LastName,
            resource.Email,
            resource.Active,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static UpdateDriverCommand ToCommand(int id, UpdateDriverResource resource)
    {
        return new UpdateDriverCommand(
            id,
            resource.FleetId,
            resource.FirstName,
            resource.LastName,
            resource.Email,
            resource.Active,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static PatchDriverCommand ToCommand(int id, PatchDriverResource resource)
    {
        return new PatchDriverCommand(
            id,
            resource.FleetId,
            resource.FirstName,
            resource.LastName,
            resource.Email,
            resource.Active,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static DriverResource ToResource(Driver entity)
    {
        return new DriverResource(
            entity.Id,
            entity.FleetId,
            entity.FirstName,
            entity.LastName,
            entity.Email,
            entity.Active,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}
