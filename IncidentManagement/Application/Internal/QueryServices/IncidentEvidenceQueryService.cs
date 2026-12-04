using Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.IncidentManagement.Application.QueryServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;


namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.QueryServices;

public class IncidentEvidenceQueryService(
    IIncidentEvidenceRepository repository,
    IIncidentRepository incidentRepository,
    IncidentFleetScope fleetScope) : IIncidentEvidenceQueryService
{
    public async Task<Result<IEnumerable<IncidentEvidence>>> Handle(GetAllIncidentEvidencesQuery query,
        CancellationToken cancellationToken)
    {
        var error = await EnsureIncidentAccessAsync(query.IncidentId, query.FleetId, cancellationToken);
        if (error is not null) return Result<IEnumerable<IncidentEvidence>>.Failure(error);

        var evidences = await repository.ListByIncidentIdAsNoTrackingAsync(query.IncidentId, cancellationToken);
        return Result<IEnumerable<IncidentEvidence>>.Success(evidences);
    }

    public async Task<Result<IncidentEvidence>> Handle(GetIncidentEvidenceByIdQuery query,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
        if (entity is null) return Result<IncidentEvidence>.Failure(IncidentErrors.EvidenceNotFound);

        var error = await EnsureIncidentAccessAsync(entity.IncidentId, query.FleetId, cancellationToken);
        return error is not null
            ? Result<IncidentEvidence>.Failure(error)
            : Result<IncidentEvidence>.Success(entity);
    }

    private async Task<Error?> EnsureIncidentAccessAsync(int incidentId, int? fleetId,
        CancellationToken cancellationToken)
    {
        var incident = await incidentRepository.FindByIdAsNoTrackingAsync(incidentId, cancellationToken);
        if (incident is null) return IncidentErrors.IncidentNotFound;
        return await fleetScope.EnsureVehicleAccessAsync(incident.VehicleId, fleetId, cancellationToken);
    }
}
