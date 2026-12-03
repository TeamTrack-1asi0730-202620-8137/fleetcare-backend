using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;

public interface IMaintenancePlanQueryService
{
    Task<IEnumerable<MaintenancePlan>> Handle(GetAllMaintenancePlansQuery query, CancellationToken cancellationToken);
    Task<MaintenancePlan?> Handle(GetMaintenancePlanByIdQuery query, CancellationToken cancellationToken);

    Task<IEnumerable<MaintenancePlanStatusView>> Handle(GetUpcomingMaintenancePlansQuery query,
        CancellationToken cancellationToken);

    Task<IEnumerable<MaintenancePlanStatusView>> Handle(GetOverdueMaintenancePlansQuery query,
        CancellationToken cancellationToken);
}
