using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Domain.Repositories;

namespace Fleet.Care.Platform.Administration.Application.Internal.QueryServices;

public class VehicleTypeQueryService(IVehicleTypeRepository repository) : IVehicleTypeQueryService
{
    public async Task<IEnumerable<VehicleType>> Handle(GetAllVehicleTypesQuery query, CancellationToken cancellationToken)
    {
        return await repository.ListAsNoTrackingAsync(cancellationToken);
    }

    public async Task<VehicleType?> Handle(GetVehicleTypeByIdQuery query, CancellationToken cancellationToken)
    {
        return await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}
