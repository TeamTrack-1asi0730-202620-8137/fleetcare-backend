using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;

namespace Fleet.Care.Platform.VehicleOperations.Application.QueryServices;

public interface IFuelRecordQueryService
{
    Task<Result<IEnumerable<FuelRecord>>> Handle(GetAllFuelRecordsQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<FuelRecord?> Handle(GetFuelRecordByIdQuery query, CancellationToken cancellationToken);
}
