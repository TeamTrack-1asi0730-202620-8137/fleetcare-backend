using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

public interface IMaintenancePartRepository : IBaseRepository<MaintenancePart>
{
    Task<IEnumerable<MaintenancePart>> ListFilteredAsNoTrackingAsync(int? MaintenanceRecordId,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Sum of quantity * unit cost of the parts of a record, optionally leaving one part out (when it is being edited).
    /// </summary>
    Task<decimal> SumCostByRecordAsync(int maintenanceRecordId, int? excludingPartId = null,
        CancellationToken cancellationToken = default);
}
