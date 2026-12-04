using Fleet.Care.Platform.IncidentManagement.Application.CommandServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Repositories;
using Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;

namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.CommandServices;

public class IncidentCommandService(IIncidentRepository repository,
    IUnitOfWork unitOfWork,
    IncidentFleetScope fleetScope,
    IExternalIncidentDataService externalData) : IIncidentCommandService
{
    public async Task<Result<Incident>> Handle(CreateIncidentCommand command, CancellationToken cancellationToken)
    {
        var error = Incident.Validate(command.VehicleId, command.IncidentTypeId, command.Severity, command.Title,
                        command.Description, command.Latitude, command.Longitude, command.Address)
                    ?? await fleetScope.EnsureVehicleAccessAsync(command.VehicleId, command.FleetId,
                        cancellationToken);
        if (error is not null) return Result<Incident>.Failure(error);
        if (!await externalData.ExistsIncidentTypeAsync(command.IncidentTypeId, cancellationToken))
            return Result<Incident>.Failure(IncidentErrors.InvalidIncidentType);
        if (command.SourceInspectionId is { } inspectionId &&
            !await externalData.InspectionBelongsToVehicleAsync(inspectionId, command.VehicleId, cancellationToken))
            return Result<Incident>.Failure(IncidentErrors.InvalidInspection);

        var entity = new Incident(command, DateTimeOffset.UtcNow);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Incident>.Success(entity);
    }

    public async Task<Result<Incident>> Handle(UpdateIncidentCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return Result<Incident>.Failure(IncidentErrors.IncidentNotFound);

        // The requester needs access to the current vehicle and to the new one.
        var error = await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, command.FleetId, cancellationToken)
                    ?? Incident.Validate(command.VehicleId, command.IncidentTypeId, command.Severity, command.Title,
                        command.Description, command.Latitude, command.Longitude, command.Address)
                    ?? await fleetScope.EnsureVehicleAccessAsync(command.VehicleId, command.FleetId,
                        cancellationToken);
        if (error is not null) return Result<Incident>.Failure(error);
        if (!await externalData.ExistsIncidentTypeAsync(command.IncidentTypeId, cancellationToken))
            return Result<Incident>.Failure(IncidentErrors.InvalidIncidentType);
        
        entity.Update(command, DateTimeOffset.UtcNow);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Incident>.Success(entity);
    }
    
    public async Task<Result<Incident>> Handle(ChangeIncidentStatusCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return Result<Incident>.Failure(IncidentErrors.IncidentNotFound);

        var error = await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, command.FleetId, cancellationToken)
                    ?? entity.ChangeStatus(command.Status, command.Resolution, DateTimeOffset.UtcNow);
        if (error is not null) return Result<Incident>.Failure(error);

        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Incident>.Success(entity);
    }
}