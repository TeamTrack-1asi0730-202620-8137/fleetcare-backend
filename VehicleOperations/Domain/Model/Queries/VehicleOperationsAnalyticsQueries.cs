namespace Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;

public record GetVehicleDistanceQuery(int VehicleId, DateTimeOffset? From = null, DateTimeOffset? To = null);
public record GetVehicleFuelConsumptionQuery(int VehicleId, DateTimeOffset? From = null, DateTimeOffset? To = null);
public record GetVehicleFuelCostQuery(int VehicleId, DateTimeOffset? From = null, DateTimeOffset? To = null);
public record GetVehicleFuelEfficiencyQuery(int VehicleId, DateTimeOffset? From = null, DateTimeOffset? To = null);
public record GetFleetEfficiencyComparisonQuery(int FleetId, DateTimeOffset? From = null, DateTimeOffset? To = null);
public record GetVehicleOperationsSummaryQuery(int VehicleId, DateTimeOffset? From = null, DateTimeOffset? To = null);
