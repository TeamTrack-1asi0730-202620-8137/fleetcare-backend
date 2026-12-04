using Fleet.Care.Platform.IncidentManagement.Application.CommandServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Repositories;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;

namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.CommandServices;

public class IncidentEvidenceCommandService(IIncidentEvidenceRepository repository,
    IIncidentRepository incidentRepository,
    IUnitOfWork unitOfWork,
    IncidentFleetScope fleetScope)
    : IIncidentEvidenceCommandService
{
    public async Task<Result<IncidentEvidence>> Handle(CreateIncidentEvidenceCommand command,
        CancellationToken cancellationToken)
    {
        var incident = await incidentRepository.FindByIdAsNoTrackingAsync(command.IncidentId, cancellationToken);
        if (incident is null) return Result<IncidentEvidence>.Failure(IncidentErrors.IncidentNotFound);

        var error = await fleetScope.EnsureVehicleAccessAsync(incident.VehicleId, command.FleetId, cancellationToken)
                    ?? IncidentEvidence.Validate(command.FileUrl, command.Description);
        if (error is not null) return Result<IncidentEvidence>.Failure(error);

        var entity = new IncidentEvidence(command, DateTimeOffset.UtcNow);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<IncidentEvidence>.Success(entity);
    }
    
}