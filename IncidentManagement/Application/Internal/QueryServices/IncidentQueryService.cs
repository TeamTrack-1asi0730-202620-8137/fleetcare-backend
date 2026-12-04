using Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.IncidentManagement.Application.QueryServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.QueryServices;

public class IncidentQueryService(IIncidentRepository repository, IncidentFleetScope fleetScope)
    : IIncidentQueryService
{
    public async Task<IEnumerable<Incident>> Handle(GetAllIncidentsQuery query, CancellationToken cancellationToken)
    {
        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(query.FleetId, cancellationToken);
        return await repository.ListFilteredAsNoTrackingAsync(query.VehicleId, query.ReportedByUserId, query.Status,
            query.SourceInspectionId, vehicleIds, cancellationToken);
    }

    public async Task<IEnumerable<Incident>> Handle(GetActiveIncidentsQuery query,
        CancellationToken cancellationToken)
    {
        var vehicleIds = await fleetScope.ResolveVehicleIdsAsync(query.FleetId, cancellationToken);
        return await repository.ListActiveAsNoTrackingAsync(vehicleIds, cancellationToken);
    }

    public async Task<Result<IEnumerable<Incident>>> Handle(GetIncidentHistoryByVehicleQuery query,
        CancellationToken cancellationToken)
    {
        var error = await fleetScope.EnsureVehicleAccessAsync(query.VehicleId, query.FleetId, cancellationToken);
        if (error is not null) return Result<IEnumerable<Incident>>.Failure(error);

        var incidents = await repository.ListFilteredAsNoTrackingAsync(query.VehicleId, null, null, null, null,
            cancellationToken);
        return Result<IEnumerable<Incident>>.Success(incidents);
    }

    public async Task<Result<Incident>> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        if (entity is null) return Result<Incident>.Failure(IncidentErrors.IncidentNotFound);

        var error = await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, query.FleetId, cancellationToken);
        return error is not null ? Result<Incident>.Failure(error) : Result<Incident>.Success(entity);
    }
}