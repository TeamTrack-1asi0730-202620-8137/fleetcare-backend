using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Repositories;
using Fleet.Care.Platform.VehicleOperations.Application.CommandServices;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Commands;
using Fleet.Care.Platform.VehicleOperations.Domain.Repositories;

namespace Fleet.Care.Platform.VehicleOperations.Application.Internal.CommandServices;

public class FuelRecordCommandService(
    IFuelRecordRepository repository,
    IMileageRecordRepository mileageRecordRepository,
    IExternalFleetService externalFleetService,
    IUnitOfWork unitOfWork) : IFuelRecordCommandService
{
    public async Task<Result<FuelRecord>> Handle(
        CreateFuelRecordCommand command,
        int currentFleetId,
        CancellationToken cancellationToken)
    {
        if (command.VehicleId <= 0)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.InvalidVehicle", "El ID del vehículo debe ser mayor a 0."));

        if (command.RegisteredByUserId <= 0)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.InvalidUser", "El usuario que registra debe ser válido."));

        if (command.Liters <= 0)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.InvalidLiters", "La cantidad de litros debe ser mayor a 0."));

        if (command.TotalCost <= 0)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.InvalidCost", "El costo total del abastecimiento debe ser mayor a 0."));

        if (command.Mileage <= 0)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.InvalidMileage", "El kilometraje del odómetro debe ser mayor a 0."));

        if (command.FueledAt > DateTimeOffset.UtcNow.AddMinutes(1))
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.FutureDate", "La fecha de abastecimiento no puede ser futura."));

        var vehicle = await externalFleetService.FetchVehicleByIdAsync(command.VehicleId, cancellationToken);
        if (vehicle is null)
            return Result<FuelRecord>.Failure(
                Error.NotFound("Vehicle.NotFound", $"El vehículo con ID {command.VehicleId} no existe."));

        if (vehicle.FleetId != currentFleetId)
            return Result<FuelRecord>.Failure(
                Error.Forbidden("Fleet.AccessDenied", "No tienes permiso para registrar abastecimientos en un vehículo de otra flota."));

        var lastMileage = await mileageRecordRepository.FindLatestByVehicleIdAsync(command.VehicleId, cancellationToken);
        if (lastMileage is not null && command.Mileage < lastMileage.Mileage)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.MileageRegression",
                    $"El kilometraje ({command.Mileage} km) no puede ser menor al último kilometraje registrado ({lastMileage.Mileage} km)."));

        var lastFuel = await repository.FindLatestByVehicleIdAsync(command.VehicleId, cancellationToken);
        if (lastFuel is not null && command.Mileage < lastFuel.Mileage)
            return Result<FuelRecord>.Failure(
                Error.Validation("Fuel.OdometerRegression",
                    $"El kilometraje ({command.Mileage} km) no puede ser menor al último abastecimiento ({lastFuel.Mileage} km)."));

        var entity = new FuelRecord(command);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<FuelRecord>.Success(entity);
    }

    public async Task<FuelRecord?> Handle(UpdateFuelRecordCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Update(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }

    public async Task<FuelRecord?> Handle(PatchFuelRecordCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Patch(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }
}
