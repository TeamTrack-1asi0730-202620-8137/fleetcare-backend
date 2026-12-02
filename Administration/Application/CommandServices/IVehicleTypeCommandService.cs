using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.Administration.Application.CommandServices;

public interface IVehicleTypeCommandService
{
    Task<Result<VehicleType>> Handle(CreateVehicleTypeCommand command, CancellationToken cancellationToken);
    Task<VehicleType?> Handle(UpdateVehicleTypeCommand command, CancellationToken cancellationToken);
    Task<VehicleType?> Handle(PatchVehicleTypeCommand command, CancellationToken cancellationToken);
}
