using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.QueryServices;

public class MaintenanceRecordQueryService(
    IMaintenanceRecordRepository repository,
    IMaintenancePartRepository partRepository,
    MaintenanceFleetScope fleetScope) : IMaintenanceRecordQueryService
{
    public async Task<IEnumerable<MaintenanceRecord>> Handle(GetAllMaintenanceRecordsQuery query,
        CancellationToken cancellationToken)
    {
        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(query.FleetId, cancellationToken);
        return await repository.ListFilteredAsNoTrackingAsync(query.MaintenancePlanId, query.VehicleId,
            query.MaintenanceType, vehicleIds, cancellationToken);
    }

    public async Task<MaintenanceRecord?> Handle(GetMaintenanceRecordByIdQuery query,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        return entity is not null && await fleetScope.CanAccessAsync(entity.VehicleId, query.FleetId, cancellationToken)
            ? entity
            : null;
    }

    public async Task<IEnumerable<MaintenanceRecord>?> Handle(GetMaintenanceHistoryByVehicleQuery query,
        CancellationToken cancellationToken)
    {
        if (await fleetScope.EnsureVehicleAccessAsync(query.VehicleId, query.FleetId, cancellationToken) is not null)
            return null;
        return await repository.ListFilteredAsNoTrackingAsync(null, query.VehicleId, null, null, cancellationToken);
    }

    public async Task<MaintenanceRecordDetail?> Handle(GetMaintenanceRecordDetailQuery query,
        CancellationToken cancellationToken)
    {
        var record = await Handle(new GetMaintenanceRecordByIdQuery(query.Id, query.FleetId), cancellationToken);
        if (record is null) return null;
        var parts = await partRepository.ListFilteredAsNoTrackingAsync(record.Id, cancellationToken);
        return new MaintenanceRecordDetail(record, parts.ToList());
    }
}
