using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;

namespace Fleet.Care.Platform.Administration.Application.QueryServices;

public interface IVehicleTypeQueryService
{
    Task<IEnumerable<VehicleType>> Handle(GetAllVehicleTypesQuery query, CancellationToken cancellationToken);
    Task<VehicleType?> Handle(GetVehicleTypeByIdQuery query, CancellationToken cancellationToken);
}
