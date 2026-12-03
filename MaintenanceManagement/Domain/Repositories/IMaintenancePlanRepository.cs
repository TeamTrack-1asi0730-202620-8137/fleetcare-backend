using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

public interface IMaintenancePlanRepository : IBaseRepository<MaintenancePlan>
{
    /// <param name="VehicleIds">When not null, only plans of these vehicles are returned (fleet scope).</param>
    Task<IEnumerable<MaintenancePlan>> ListFilteredAsNoTrackingAsync(int? VehicleId, int? RelatedIncidentId,
        string? Status, string? MaintenanceType, IReadOnlyCollection<int>? VehicleIds = null,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<MaintenancePlan>> ListPendingAsNoTrackingAsync(int? VehicleId,
        IReadOnlyCollection<int>? VehicleIds = null, CancellationToken cancellationToken = default);
}
