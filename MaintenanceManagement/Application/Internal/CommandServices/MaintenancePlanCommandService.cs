using Fleet.Care.Platform.MaintenanceManagement.Application.CommandServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.CommandServices;

public class MaintenancePlanCommandService(
    IMaintenancePlanRepository repository,
    IExternalVehicleService vehicles,
    MaintenanceFleetScope fleetScope,
    IUnitOfWork unitOfWork) : IMaintenancePlanCommandService
{
    /// <summary>
    ///     Schedules a maintenance by target date (US24) and/or target mileage (US25).
    /// </summary>
    public async Task<Result<MaintenancePlan>> Handle(CreateMaintenancePlanCommand command,
        CancellationToken cancellationToken)
    {
        var entity = new MaintenancePlan(command);
        var error = entity.Validate()
                    ?? await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, command.RequesterFleetId,
                        cancellationToken);
        if (error is null)
        {
            var mileages = await vehicles.FetchCurrentMileagesAsync([entity.VehicleId], cancellationToken);
            error = entity.ValidateScheduling(MaintenanceClock.Today,
                mileages.TryGetValue(entity.VehicleId, out var km) ? km : null);
        }

        if (error is not null) return Result<MaintenancePlan>.Failure(error);

        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePlan>.Success(entity);
    }

    public Task<Result<MaintenancePlan>> Handle(UpdateMaintenancePlanCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Update(command), cancellationToken);
    }

    public Task<Result<MaintenancePlan>> Handle(PatchMaintenancePlanCommand command,
        CancellationToken cancellationToken)
    {
        return ChangeAsync(command.Id, command.RequesterFleetId, e => e.Patch(command), cancellationToken);
    }

    public async Task<Result<MaintenancePlan>> Handle(DeleteMaintenancePlanCommand command,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null || !await fleetScope.CanAccessAsync(entity.VehicleId, command.RequesterFleetId,
                cancellationToken))
            return Result<MaintenancePlan>.Failure(MaintenanceErrors.PlanNotFound);

        repository.Remove(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePlan>.Success(entity);
    }

    private async Task<Result<MaintenancePlan>> ChangeAsync(int id, int? fleetId, Action<MaintenancePlan> change,
        CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(id, cancellationToken);
        if (entity is null || !await fleetScope.CanAccessAsync(entity.VehicleId, fleetId, cancellationToken))
            return Result<MaintenancePlan>.Failure(MaintenanceErrors.PlanNotFound);

        change(entity);
        var error = entity.Validate()
                    ?? await fleetScope.EnsureVehicleAccessAsync(entity.VehicleId, fleetId, cancellationToken);
        if (error is not null) return Result<MaintenancePlan>.Failure(error);

        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenancePlan>.Success(entity);
    }
}
