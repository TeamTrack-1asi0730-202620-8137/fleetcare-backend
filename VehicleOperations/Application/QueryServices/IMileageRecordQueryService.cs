using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;

namespace Fleet.Care.Platform.VehicleOperations.Application.QueryServices;

public interface IMileageRecordQueryService
{
    Task<Result<IEnumerable<MileageRecord>>> Handle(GetAllMileageRecordsQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<MileageRecord?> Handle(GetMileageRecordByIdQuery query, CancellationToken cancellationToken);
}
