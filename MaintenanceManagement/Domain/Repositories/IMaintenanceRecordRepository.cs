using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

public interface IMaintenanceRecordRepository : IBaseRepository<MaintenanceRecord>
{
    /// <param name="VehicleIds">When not null, only records of these vehicles are returned (fleet scope).</param>
    Task<IEnumerable<MaintenanceRecord>> ListFilteredAsNoTrackingAsync(int? MaintenancePlanId, int? VehicleId,
        string? MaintenanceType, IReadOnlyCollection<int>? VehicleIds = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForPlanAsync(int maintenancePlanId, CancellationToken cancellationToken = default);
}
