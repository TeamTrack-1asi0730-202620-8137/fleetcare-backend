using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Repositories;
using Fleet.Care.Platform.VehicleOperations.Application.CommandServices;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Commands;
using Fleet.Care.Platform.VehicleOperations.Domain.Repositories;

namespace Fleet.Care.Platform.VehicleOperations.Application.Internal.CommandServices;

public class MileageRecordCommandService(
    IMileageRecordRepository repository,
    IExternalFleetService externalFleetService,
    IUnitOfWork unitOfWork) : IMileageRecordCommandService
{
    public async Task<Result<MileageRecord>> Handle(
        CreateMileageRecordCommand command,
        int currentFleetId,
        CancellationToken cancellationToken)
    {
        if (command.VehicleId <= 0)
            return Result<MileageRecord>.Failure(
                Error.Validation("Mileage.InvalidVehicle", "El ID del vehículo debe ser mayor a 0."));

        if (command.RegisteredByUserId <= 0)
            return Result<MileageRecord>.Failure(
                Error.Validation("Mileage.InvalidUser", "El usuario que registra debe ser válido."));

        if (command.Mileage <= 0)
            return Result<MileageRecord>.Failure(
                Error.Validation("Mileage.InvalidValue", "El kilometraje debe ser mayor a 0."));

        if (command.RecordedAt > DateTimeOffset.UtcNow.AddMinutes(1))
            return Result<MileageRecord>.Failure(
                Error.Validation("Mileage.FutureDate", "La fecha de registro no puede ser futura."));

        var vehicle = await externalFleetService.FetchVehicleByIdAsync(command.VehicleId, cancellationToken);
        if (vehicle is null)
            return Result<MileageRecord>.Failure(
                Error.NotFound("Vehicle.NotFound", $"El vehículo con ID {command.VehicleId} no existe."));

        if (vehicle.FleetId != currentFleetId)
            return Result<MileageRecord>.Failure(
                Error.Forbidden("Fleet.AccessDenied", "No tienes permiso para registrar kilometraje en un vehículo de otra flota."));

        var lastRecord = await repository.FindLatestByVehicleIdAsync(command.VehicleId, cancellationToken);
        if (lastRecord is not null && command.Mileage < lastRecord.Mileage)
            return Result<MileageRecord>.Failure(
                Error.Validation("Mileage.Regression",
                    $"El kilometraje ({command.Mileage} km) no puede ser menor al último registrado ({lastRecord.Mileage} km)."));

        var entity = new MileageRecord(command);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MileageRecord>.Success(entity);
    }

    public async Task<MileageRecord?> Handle(UpdateMileageRecordCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Update(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }

    public async Task<MileageRecord?> Handle(PatchMileageRecordCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Patch(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }
}
