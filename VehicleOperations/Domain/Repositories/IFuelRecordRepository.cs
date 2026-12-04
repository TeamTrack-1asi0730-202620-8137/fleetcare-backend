using Fleet.Care.Platform.Shared.Domain.Repositories;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;

namespace Fleet.Care.Platform.VehicleOperations.Domain.Repositories;

public interface IFuelRecordRepository : IBaseRepository<FuelRecord>
{
    Task<FuelRecord?> FindLatestByVehicleIdAsync(int vehicleId, CancellationToken cancellationToken = default);

    Task<IEnumerable<FuelRecord>> ListFilteredByFleetVehiclesAsync(
        IEnumerable<int> allowedVehicleIds,
        int? registeredByUserId = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default);
}
