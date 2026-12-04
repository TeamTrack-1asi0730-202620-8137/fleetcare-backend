using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.QueryServices;

public class MaintenancePartQueryService(
    IMaintenancePartRepository repository,
    IMaintenanceRecordRepository recordRepository,
    MaintenanceFleetScope fleetScope) : IMaintenancePartQueryService
{
    public async Task<IEnumerable<MaintenancePart>> Handle(GetAllMaintenancePartsQuery query,
        CancellationToken cancellationToken)
    {
        var parts = await repository.ListFilteredAsNoTrackingAsync(query.MaintenanceRecordId, cancellationToken);
        if (!query.FleetId.HasValue) return parts;

        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(query.FleetId, cancellationToken);
        var recordIds = (await recordRepository.ListFilteredAsNoTrackingAsync(null, null, null, vehicleIds,
                cancellationToken))
            .Select(r => r.Id).ToHashSet();
        return parts.Where(p => recordIds.Contains(p.MaintenanceRecordId));
    }

    public async Task<MaintenancePart?> Handle(GetMaintenancePartByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        if (entity is null || !query.FleetId.HasValue) return entity;
        var record = await recordRepository.FindByIdAsNoTrackingAsync(entity.MaintenanceRecordId, cancellationToken);
        return record is not null && await fleetScope.CanAccessAsync(record.VehicleId, query.FleetId, cancellationToken)
            ? entity
            : null;
    }
}
