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

public class MaintenanceRecordCommandService(
    IMaintenanceRecordRepository repository,
    IMaintenancePlanRepository planRepository,
    IMaintenancePartRepository partRepository,
    MaintenanceFleetScope fleetScope,
    IUnitOfWork unitOfWork) : IMaintenanceRecordCommandService
{
    /// <summary>
    ///     Registers a performed maintenance (US28) with its works (US29) and cost (US31).
    ///     When it attends a plan, the plan is marked as completed.
    /// </summary>
    public async Task<Result<MaintenanceRecord>> Handle(CreateMaintenanceRecordCommand command,
        CancellationToken cancellationToken)
    {
        var entity = new MaintenanceRecord(command);
        var error = entity.Validate(MaintenanceClock.Today)
                    ?? await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, command.RequesterFleetId,
                        cancellationToken);
        if (error is not null) return Result<MaintenanceRecord>.Failure(error);

        if (entity.MaintenancePlanId.HasValue)
        {
            var plan = await planRepository.FindByIdAsync(entity.MaintenancePlanId.Value, cancellationToken);
            error = plan is null ? MaintenanceErrors.PlanNotFound
                : plan.VehicleId != entity.VehicleId ? MaintenanceErrors.PlanVehicleMismatch
                : plan.IsCompleted ? MaintenanceErrors.PlanAlreadyCompleted
                : null;
            if (error is not null) return Result<MaintenanceRecord>.Failure(error);
            plan!.MarkAsCompleted();
            planRepository.Update(plan);
        }

        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenanceRecord>.Success(entity);
    }

    public Task<Result<MaintenanceRecord>> Handle(UpdateMaintenanceRecordCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Update(command), cancellationToken);
    }

    public Task<Result<MaintenanceRecord>> Handle(PatchMaintenanceRecordCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Patch(command), cancellationToken);
    }

    /// <summary>
    ///     Removes a performed maintenance and its parts; the plan it attended goes back to pending.
    /// </summary>
    public async Task<Result<MaintenanceRecord>> Handle(DeleteMaintenanceRecordCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null || !await fleetScope.CanAccessAsync(entity.VehicleId, command.RequesterFleetId,
                cancellationToken))
            return Result<MaintenanceRecord>.Failure(MaintenanceErrors.RecordNotFound);

        if (entity.MaintenancePlanId.HasValue)
        {
            var plan = await planRepository.FindByIdAsync(entity.MaintenancePlanId.Value, cancellationToken);
            if (plan is not null)
            {
                plan.Reopen();
                planRepository.Update(plan);
            }
        }

        repository.Remove(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenanceRecord>.Success(entity);
    }

    private async Task<Result<MaintenanceRecord>> ChangeAsync(int id, int? fleetId,
        Action<MaintenanceRecord> change, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(id, cancellationToken);
        if (entity is null || !await fleetScope.CanAccessAsync(entity.VehicleId, fleetId, cancellationToken))
            return Result<MaintenanceRecord>.Failure(MaintenanceErrors.RecordNotFound);

        change(entity);
        var partsCost = await partRepository.SumCostByRecordAsync(entity.Id, null, cancellationToken);
        Error? error = entity.Validate(MaintenanceClock.Today, partsCost)
                       ?? await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, fleetId, cancellationToken);
        if (error is not null) return Result<MaintenanceRecord>.Failure(error);

        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenanceRecord>.Success(entity);
    }
}
