using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.QueryServices;

public class MaintenancePlanQueryService(
    IMaintenancePlanRepository repository,
    IExternalVehicleService vehicles,
    MaintenanceFleetScope fleetScope) : IMaintenancePlanQueryService
{
    public async Task<IEnumerable<MaintenancePlan>> Handle(GetAllMaintenancePlansQuery query,
        CancellationToken cancellationToken)
    {
        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(query.FleetId, cancellationToken);
        return await repository.ListFilteredAsNoTrackingAsync(query.VehicleId, query.RelatedIncidentId, query.Status,
            query.MaintenanceType, vehicleIds, cancellationToken);
    }

    public async Task<MaintenancePlan?> Handle(GetMaintenancePlanByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        return entity is not null && await fleetScope.CanAccessAsync(entity.VehicleId, query.FleetId, cancellationToken)
            ? entity
            : null;
    }

    public async Task<IEnumerable<MaintenancePlanStatusView>> Handle(GetUpcomingMaintenancePlansQuery query,
        CancellationToken cancellationToken)
    {
        var views = await ResolvePendingAsync(query.VehicleId, query.FleetId, cancellationToken);
        return views.Where(v => v.EffectiveStatus == MaintenanceStatus.Upcoming)
            .OrderBy(v => v.Plan.ScheduledDate ?? DateOnly.MaxValue)
            .ThenBy(v => v.Plan.TargetMileage - v.CurrentMileage ?? decimal.MaxValue);
    }

    public async Task<IEnumerable<MaintenancePlanStatusView>> Handle(GetOverdueMaintenancePlansQuery query,
        CancellationToken cancellationToken)
    {
        var views = await ResolvePendingAsync(query.VehicleId, query.FleetId, cancellationToken);
        return views.Where(v => v.EffectiveStatus == MaintenanceStatus.Overdue)
            .OrderBy(v => v.Plan.ScheduledDate ?? DateOnly.MaxValue);
    }

    private async Task<List<MaintenancePlanStatusView>> ResolvePendingAsync(int? vehicleId, int? fleetId,
        CancellationToken cancellationToken)
    {
        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(fleetId, cancellationToken);
        var plans = (await repository.ListPendingAsNoTrackingAsync(vehicleId, vehicleIds, cancellationToken)).ToList();
        var mileages = await vehicles.FetchCurrentMileagesAsync(plans.Select(p => p.VehicleId).Distinct().ToList(),
            cancellationToken);
        var today = MaintenanceClock.Today;

        return plans.Select(plan =>
        {
            decimal? km = mileages.TryGetValue(plan.VehicleId, out var value) ? value : null;
            return new MaintenancePlanStatusView(plan, km, plan.ResolveStatus(today, km),
                plan.IsOverdueByDate(today), plan.IsOverdueByMileage(km));
        }).ToList();
    }
}
