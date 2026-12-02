using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;

public static class VehicleTypeAssemblers
{
    public static CreateVehicleTypeCommand ToCommand(CreateVehicleTypeResource resource)
    {
        return new CreateVehicleTypeCommand(
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static UpdateVehicleTypeCommand ToCommand(int id, UpdateVehicleTypeResource resource)
    {
        return new UpdateVehicleTypeCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static PatchVehicleTypeCommand ToCommand(int id, PatchVehicleTypeResource resource)
    {
        return new PatchVehicleTypeCommand(
            id,
            resource.Name,
            resource.Detail,
            resource.CreatedAt,
            resource.UpdatedAt);
    }

    public static VehicleTypeResource ToResource(VehicleType entity)
    {
        return new VehicleTypeResource(
            entity.Id,
            entity.Name,
            entity.Detail,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}
