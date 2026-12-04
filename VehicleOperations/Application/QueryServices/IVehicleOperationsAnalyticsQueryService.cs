using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;
using Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.VehicleOperations.Application.QueryServices;

public interface IVehicleOperationsAnalyticsQueryService
{
    Task<Result<DistanceSummaryResource>> Handle(GetVehicleDistanceQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<Result<FuelConsumptionResource>> Handle(GetVehicleFuelConsumptionQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<Result<FuelCostResource>> Handle(GetVehicleFuelCostQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<Result<FuelEfficiencyResource>> Handle(GetVehicleFuelEfficiencyQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<Result<FleetEfficiencyComparisonResource>> Handle(GetFleetEfficiencyComparisonQuery query, int currentFleetId, CancellationToken cancellationToken);
    Task<Result<VehicleOperationsSummaryResource>> Handle(GetVehicleOperationsSummaryQuery query, int currentFleetId, CancellationToken cancellationToken);
}
