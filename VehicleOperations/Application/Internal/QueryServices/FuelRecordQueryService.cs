using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Application.QueryServices;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;
using Fleet.Care.Platform.VehicleOperations.Domain.Repositories;

namespace Fleet.Care.Platform.VehicleOperations.Application.Internal.QueryServices;

public class FuelRecordQueryService(
    IFuelRecordRepository repository,
    IExternalFleetService externalFleetService) : IFuelRecordQueryService
{
    public async Task<Result<IEnumerable<FuelRecord>>> Handle(
        GetAllFuelRecordsQuery query,
        int currentFleetId,
        CancellationToken cancellationToken)
    {
        if (query.From.HasValue && query.To.HasValue && query.From.Value > query.To.Value)
            return Result<IEnumerable<FuelRecord>>.Failure(
                Error.Validation("DateRange.Invalid", "La fecha inicial ('from') no puede ser mayor a la fecha final ('to')."));

        if (query.VehicleId.HasValue)
        {
            var vehicle = await externalFleetService.FetchVehicleByIdAsync(query.VehicleId.Value, cancellationToken);
            if (vehicle is null)
                return Result<IEnumerable<FuelRecord>>.Failure(
                    Error.NotFound("Vehicle.NotFound", $"El vehículo con ID {query.VehicleId.Value} no existe."));

            if (vehicle.FleetId != currentFleetId)
                return Result<IEnumerable<FuelRecord>>.Failure(
                    Error.Forbidden("Fleet.AccessDenied", "No tienes acceso al historial de combustible de un vehículo de otra flota."));

            var vehicleRecords = await repository.ListFilteredByFleetVehiclesAsync(
                [query.VehicleId.Value], query.RegisteredByUserId, query.From, query.To, cancellationToken);
            return Result<IEnumerable<FuelRecord>>.Success(vehicleRecords);
        }

        var fleetVehicles = await externalFleetService.FetchVehiclesByFleetIdAsync(currentFleetId, cancellationToken);
        var allowedIds = fleetVehicles.Select(v => v.VehicleId).ToList();
        var records = await repository.ListFilteredByFleetVehiclesAsync(
            allowedIds, query.RegisteredByUserId, query.From, query.To, cancellationToken);

        return Result<IEnumerable<FuelRecord>>.Success(records);
    }

    public async Task<FuelRecord?> Handle(GetFuelRecordByIdQuery query, CancellationToken cancellationToken)
    {
        return await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}
