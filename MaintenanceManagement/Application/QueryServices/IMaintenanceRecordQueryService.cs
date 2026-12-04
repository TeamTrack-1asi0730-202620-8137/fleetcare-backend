using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;

public interface IMaintenanceRecordQueryService
{
    Task<IEnumerable<MaintenanceRecord>> Handle(GetAllMaintenanceRecordsQuery query,
        CancellationToken cancellationToken);

    Task<MaintenanceRecord?> Handle(GetMaintenanceRecordByIdQuery query, CancellationToken cancellationToken);

    /// <returns>null when the vehicle is outside the requester's fleet.</returns>
    Task<IEnumerable<MaintenanceRecord>?> Handle(GetMaintenanceHistoryByVehicleQuery query,
        CancellationToken cancellationToken);

    Task<MaintenanceRecordDetail?> Handle(GetMaintenanceRecordDetailQuery query, CancellationToken cancellationToken);
}
