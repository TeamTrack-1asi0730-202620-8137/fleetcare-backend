namespace Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;

public record DistanceSummaryResource(
    int VehicleId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    decimal StartMileageKm,
    decimal EndMileageKm,
    decimal DistanceKm,
    int RecordsCount
);

public record FuelConsumptionResource(
    int VehicleId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    decimal TotalLiters,
    int RefuelsCount
);

public record FuelCostResource(
    int VehicleId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    decimal TotalCost,
    decimal AverageCostPerLiter,
    int RefuelsCount
);

public record FuelEfficiencyResource(
    int VehicleId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    bool HasSufficientData,
    decimal? EfficiencyKmPerLiter,
    decimal DistanceKm,
    decimal ConsideredLiters,
    string? Message
);

public record VehicleEfficiencyComparisonItemResource(
    int VehicleId,
    string PlateNumber,
    string Brand,
    string Model,
    bool HasSufficientData,
    decimal? EfficiencyKmPerLiter,
    decimal DistanceKm,
    decimal ConsideredLiters,
    string StatusMessage
);

public record FleetEfficiencyComparisonResource(
    int FleetId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    IEnumerable<VehicleEfficiencyComparisonItemResource> Vehicles
);

public record VehicleOperationsSummaryResource(
    int VehicleId,
    int FleetId,
    string PlateNumber,
    DateTimeOffset? From,
    DateTimeOffset? To,
    decimal DistanceKm,
    decimal TotalLiters,
    decimal TotalCost,
    bool HasSufficientEfficiencyData,
    decimal? FuelEfficiencyKmPerLiter,
    string? EfficiencyMessage,
    int MileageRecordsCount,
    int FuelRecordsCount
);
