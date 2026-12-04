using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Application.QueryServices;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;
using Fleet.Care.Platform.VehicleOperations.Domain.Repositories;
using Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.VehicleOperations.Application.Internal.QueryServices;

public class VehicleOperationsAnalyticsQueryService(
    IMileageRecordRepository mileageRecordRepository,
    IFuelRecordRepository fuelRecordRepository,
    IExternalFleetService externalFleetService) : IVehicleOperationsAnalyticsQueryService
{
    private async Task<Result<FleetVehicleInfo>> AuthorizeVehicleAsync(
        int vehicleId, int currentFleetId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return Result<FleetVehicleInfo>.Failure(
                Error.Validation("DateRange.Invalid", "La fecha inicial ('from') no puede ser mayor a la fecha final ('to')."));

        var vehicle = await externalFleetService.FetchVehicleByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null)
            return Result<FleetVehicleInfo>.Failure(
                Error.NotFound("Vehicle.NotFound", $"El vehículo con ID {vehicleId} no existe."));

        if (vehicle.FleetId != currentFleetId)
            return Result<FleetVehicleInfo>.Failure(
                Error.Forbidden("Fleet.AccessDenied", "No tienes acceso a las operaciones de un vehículo de otra flota."));

        return Result<FleetVehicleInfo>.Success(vehicle);
    }

    // US36 - Distancia recorrida por periodo
    public async Task<Result<DistanceSummaryResource>> Handle(
        GetVehicleDistanceQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        var auth = await AuthorizeVehicleAsync(query.VehicleId, currentFleetId, query.From, query.To, cancellationToken);
        if (auth.IsFailure) return Result<DistanceSummaryResource>.Failure(auth.DomainError);

        var records = (await mileageRecordRepository.ListFilteredByFleetVehiclesAsync(
                [query.VehicleId], null, query.From, query.To, cancellationToken))
            .OrderBy(r => r.RecordedAt)
            .ThenBy(r => r.Id)
            .ToList();

        if (records.Count < 2)
        {
            var single = records.FirstOrDefault()?.Mileage ?? 0m;
            return Result<DistanceSummaryResource>.Success(
                new DistanceSummaryResource(query.VehicleId, query.From, query.To, single, single, 0m, records.Count));
        }

        var startKm = records.First().Mileage;
        var endKm = records.Last().Mileage;
        var distance = Math.Max(0m, endKm - startKm);

        return Result<DistanceSummaryResource>.Success(
            new DistanceSummaryResource(query.VehicleId, query.From, query.To, startKm, endKm, distance, records.Count));
    }

    // US39 - Consumo de combustible (litros) por periodo
    public async Task<Result<FuelConsumptionResource>> Handle(
        GetVehicleFuelConsumptionQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        var auth = await AuthorizeVehicleAsync(query.VehicleId, currentFleetId, query.From, query.To, cancellationToken);
        if (auth.IsFailure) return Result<FuelConsumptionResource>.Failure(auth.DomainError);

        var records = (await fuelRecordRepository.ListFilteredByFleetVehiclesAsync(
            [query.VehicleId], null, query.From, query.To, cancellationToken)).ToList();

        var totalLiters = records.Sum(r => r.Liters);

        return Result<FuelConsumptionResource>.Success(
            new FuelConsumptionResource(query.VehicleId, query.From, query.To, totalLiters, records.Count));
    }

    // US40 - Gasto acumulado de combustible por periodo
    public async Task<Result<FuelCostResource>> Handle(
        GetVehicleFuelCostQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        var auth = await AuthorizeVehicleAsync(query.VehicleId, currentFleetId, query.From, query.To, cancellationToken);
        if (auth.IsFailure) return Result<FuelCostResource>.Failure(auth.DomainError);

        var records = (await fuelRecordRepository.ListFilteredByFleetVehiclesAsync(
            [query.VehicleId], null, query.From, query.To, cancellationToken)).ToList();

        var totalCost = records.Sum(r => r.TotalCost);
        var totalLiters = records.Sum(r => r.Liters);
        var avgCostPerLiter = totalLiters > 0 ? Math.Round(totalCost / totalLiters, 2) : 0m;

        return Result<FuelCostResource>.Success(
            new FuelCostResource(query.VehicleId, query.From, query.To, totalCost, avgCostPerLiter, records.Count));
    }

    // US41 - Rendimiento km/L con caso "información insuficiente"
    public async Task<Result<FuelEfficiencyResource>> Handle(
        GetVehicleFuelEfficiencyQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        var auth = await AuthorizeVehicleAsync(query.VehicleId, currentFleetId, query.From, query.To, cancellationToken);
        if (auth.IsFailure) return Result<FuelEfficiencyResource>.Failure(auth.DomainError);

        var efficiency = await ComputeEfficiencyAsync(query.VehicleId, query.From, query.To, cancellationToken);
        return Result<FuelEfficiencyResource>.Success(efficiency);
    }

    private async Task<FuelEfficiencyResource> ComputeEfficiencyAsync(
        int vehicleId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken)
    {
        var mileageRecords = (await mileageRecordRepository.ListFilteredByFleetVehiclesAsync(
                [vehicleId], null, from, to, cancellationToken))
            .OrderBy(r => r.RecordedAt)
            .ThenBy(r => r.Id)
            .ToList();

        var fuelRecords = (await fuelRecordRepository.ListFilteredByFleetVehiclesAsync(
                [vehicleId], null, from, to, cancellationToken))
            .OrderBy(r => r.FueledAt)
            .ThenBy(r => r.Id)
            .ToList();

        var distanceKm = mileageRecords.Count >= 2
            ? Math.Max(0m, mileageRecords.Last().Mileage - mileageRecords.First().Mileage)
            : 0m;

        // Se excluye el primer abastecimiento del periodo (línea base del tanque)
        var consideredLiters = fuelRecords.Count >= 2
            ? fuelRecords.Skip(1).Sum(r => r.Liters)
            : 0m;

        if (mileageRecords.Count < 2 || fuelRecords.Count < 2 || distanceKm <= 0 || consideredLiters <= 0)
        {
            return new FuelEfficiencyResource(
                vehicleId,
                from,
                to,
                HasSufficientData: false,
                EfficiencyKmPerLiter: null,
                DistanceKm: distanceKm,
                ConsideredLiters: consideredLiters,
                Message: "Información insuficiente para calcular el rendimiento"
            );
        }

        return new FuelEfficiencyResource(
            vehicleId,
            from,
            to,
            HasSufficientData: true,
            EfficiencyKmPerLiter: Math.Round(distanceKm / consideredLiters, 2),
            DistanceKm: distanceKm,
            ConsideredLiters: consideredLiters,
            Message: null
        );
    }

    // US42 - Comparar rendimiento de toda la flota indicando vehículos sin datos
    public async Task<Result<FleetEfficiencyComparisonResource>> Handle(
        GetFleetEfficiencyComparisonQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        if (query.FleetId != currentFleetId)
            return Result<FleetEfficiencyComparisonResource>.Failure(
                Error.Forbidden("Fleet.AccessDenied", "No tienes permiso para consultar el rendimiento de otra flota."));

        if (query.From.HasValue && query.To.HasValue && query.From.Value > query.To.Value)
            return Result<FleetEfficiencyComparisonResource>.Failure(
                Error.Validation("DateRange.Invalid", "La fecha inicial ('from') no puede ser mayor a la fecha final ('to')."));

        var fleetVehicles = await externalFleetService.FetchVehiclesByFleetIdAsync(query.FleetId, cancellationToken);
        var items = new List<VehicleEfficiencyComparisonItemResource>();

        foreach (var vehicle in fleetVehicles)
        {
            var eff = await ComputeEfficiencyAsync(vehicle.VehicleId, query.From, query.To, cancellationToken);
            items.Add(new VehicleEfficiencyComparisonItemResource(
                vehicle.VehicleId,
                vehicle.PlateNumber,
                vehicle.Brand,
                vehicle.Model,
                eff.HasSufficientData,
                eff.EfficiencyKmPerLiter,
                eff.DistanceKm,
                eff.ConsideredLiters,
                eff.HasSufficientData ? "Datos completos" : "Sin datos suficientes"
            ));
        }

        var ordered = items
            .OrderByDescending(v => v.HasSufficientData)
            .ThenByDescending(v => v.EfficiencyKmPerLiter ?? 0m)
            .ToList();

        return Result<FleetEfficiencyComparisonResource>.Success(
            new FleetEfficiencyComparisonResource(query.FleetId, query.From, query.To, ordered));
    }

    // US43 - Resumen operativo por periodo bloqueando otra flota
    public async Task<Result<VehicleOperationsSummaryResource>> Handle(
        GetVehicleOperationsSummaryQuery query, int currentFleetId, CancellationToken cancellationToken)
    {
        var auth = await AuthorizeVehicleAsync(query.VehicleId, currentFleetId, query.From, query.To, cancellationToken);
        if (auth.IsFailure) return Result<VehicleOperationsSummaryResource>.Failure(auth.DomainError);

        var mileageRecords = (await mileageRecordRepository.ListFilteredByFleetVehiclesAsync(
                [query.VehicleId], null, query.From, query.To, cancellationToken))
            .OrderBy(r => r.RecordedAt)
            .ThenBy(r => r.Id)
            .ToList();

        var fuelRecords = (await fuelRecordRepository.ListFilteredByFleetVehiclesAsync(
                [query.VehicleId], null, query.From, query.To, cancellationToken))
            .OrderBy(r => r.FueledAt)
            .ThenBy(r => r.Id)
            .ToList();

        var distanceKm = mileageRecords.Count >= 2
            ? Math.Max(0m, mileageRecords.Last().Mileage - mileageRecords.First().Mileage)
            : 0m;

        var totalLiters = fuelRecords.Sum(r => r.Liters);
        var totalCost = fuelRecords.Sum(r => r.TotalCost);
        var eff = await ComputeEfficiencyAsync(query.VehicleId, query.From, query.To, cancellationToken);

        return Result<VehicleOperationsSummaryResource>.Success(new VehicleOperationsSummaryResource(
            query.VehicleId,
            auth.Value.FleetId,
            auth.Value.PlateNumber,
            query.From,
            query.To,
            distanceKm,
            totalLiters,
            totalCost,
            eff.HasSufficientData,
            eff.EfficiencyKmPerLiter,
            eff.Message,
            mileageRecords.Count,
            fuelRecords.Count
        ));
    }
}
