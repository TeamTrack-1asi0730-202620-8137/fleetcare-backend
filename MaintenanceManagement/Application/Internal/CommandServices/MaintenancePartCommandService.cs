using Fleet.Care.Platform.MaintenanceManagement.Application.CommandServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.CommandServices;

public class MaintenancePartCommandService(
    IMaintenancePartRepository repository,
    IMaintenanceRecordRepository recordRepository,
    MaintenanceFleetScope fleetScope,
    IUnitOfWork unitOfWork) : IMaintenancePartCommandService
{
    /// <summary>
    ///     Registers a part replaced during a performed maintenance (US30).
    /// </summary>
    public async Task<Result<MaintenancePart>> Handle(CreateMaintenancePartCommand command,
        CancellationToken cancellationToken)
    {
        var entity = new MaintenancePart(command);
        var error = entity.Validate()
                    ?? await CheckRecordAsync(entity, null, command.RequesterFleetId, cancellationToken);
        if (error is not null) return Result<MaintenancePart>.Failure(error);

        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePart>.Success(entity);
    }

    public Task<Result<MaintenancePart>> Handle(UpdateMaintenancePartCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Update(command), cancellationToken);
    }

    public Task<Result<MaintenancePart>> Handle(PatchMaintenancePartCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Patch(command), cancellationToken);
    }

    public async Task<Result<MaintenancePart>> Handle(DeleteMaintenancePartCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return Result<MaintenancePart>.Failure(MaintenanceErrors.PartNotFound);
        var record = await recordRepository.FindByIdAsNoTrackingAsync(entity.MaintenanceRecordId, cancellationToken);
        if (record is null ||
            !await fleetScope.CanAccessAsync(record.VehicleId, command.RequesterFleetId, cancellationToken))
            return Result<MaintenancePart>.Failure(MaintenanceErrors.PartNotFound);

        repository.Remove(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePart>.Success(entity);
    }

    private async Task<Result<MaintenancePart>> ChangeAsync(int id, int? fleetId, Action<MaintenancePart> change,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(id, cancellationToken);
        if (entity is null) return Result<MaintenancePart>.Failure(MaintenanceErrors.PartNotFound);
        var current = await recordRepository.FindByIdAsNoTrackingAsync(entity.MaintenanceRecordId, cancellationToken);
        if (current is null || !await fleetScope.CanAccessAsync(current.VehicleId, fleetId, cancellationToken))
            return Result<MaintenancePart>.Failure(MaintenanceErrors.PartNotFound);

        change(entity);
        var error = entity.Validate() ?? await CheckRecordAsync(entity, entity.Id, fleetId, cancellationToken);
        if (error is not null) return Result<MaintenancePart>.Failure(error);

        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePart>.Success(entity);
    }

    /// <summary>
    ///     The part must belong to an accessible record whose total cost still covers every part (US31).
    /// </summary>
    private async Task<Error?> CheckRecordAsync(MaintenancePart part, int? existingPartId, int? fleetId,
        CancellationToken cancellationToken)
    {
        var record = await recordRepository.FindByIdAsNoTrackingAsync(part.MaintenanceRecordId, cancellationToken);
        if (record is null || !await fleetScope.CanAccessAsync(record.VehicleId, fleetId, cancellationToken))
            return MaintenanceErrors.RecordNotFound;

        var otherParts = await repository.SumCostByRecordAsync(record.Id, existingPartId, cancellationToken);
        return otherParts + part.Subtotal > record.TotalCost ? MaintenanceErrors.CostBelowParts : null;
    }
}
