using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Application.QueryServices;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.VehicleOperations.Interfaces.Rest;

[ApiController]
[Authorize]
[Produces("application/json")]
[Tags("Vehicle Operations Analytics")]
public class VehicleOperationsAnalyticsController(
    IVehicleOperationsAnalyticsQueryService analyticsQueryService,
    IExternalFleetService externalFleetService) : ControllerBase
{
    [HttpGet("api/v1/vehicles/{vehicleId:int}/operations/distance")]
    public Task<IActionResult> GetDistance(
        int vehicleId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            fleetId => analyticsQueryService.Handle(new GetVehicleDistanceQuery(vehicleId, from, to), fleetId, cancellationToken),
            cancellationToken);

    [HttpGet("api/v1/vehicles/{vehicleId:int}/operations/fuel-consumption")]
    public Task<IActionResult> GetFuelConsumption(
        int vehicleId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            fleetId => analyticsQueryService.Handle(new GetVehicleFuelConsumptionQuery(vehicleId, from, to), fleetId, cancellationToken),
            cancellationToken);

    [HttpGet("api/v1/vehicles/{vehicleId:int}/operations/fuel-cost")]
    public Task<IActionResult> GetFuelCost(
        int vehicleId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            fleetId => analyticsQueryService.Handle(new GetVehicleFuelCostQuery(vehicleId, from, to), fleetId, cancellationToken),
            cancellationToken);

    [HttpGet("api/v1/vehicles/{vehicleId:int}/operations/fuel-efficiency")]
    public Task<IActionResult> GetFuelEfficiency(
        int vehicleId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            fleetId => analyticsQueryService.Handle(new GetVehicleFuelEfficiencyQuery(vehicleId, from, to), fleetId, cancellationToken),
            cancellationToken);

    [HttpGet("api/v1/vehicles/{vehicleId:int}/operations/summary")]
    public Task<IActionResult> GetSummary(
        int vehicleId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            fleetId => analyticsQueryService.Handle(new GetVehicleOperationsSummaryQuery(vehicleId, from, to), fleetId, cancellationToken),
            cancellationToken);

    [HttpGet("api/v1/fleets/{fleetId:int}/fuel-efficiency/comparison")]
    public Task<IActionResult> CompareFleetEfficiency(
        int fleetId,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(
            userFleetId => analyticsQueryService.Handle(new GetFleetEfficiencyComparisonQuery(fleetId, from, to), userFleetId, cancellationToken),
            cancellationToken);

    private async Task<IActionResult> ExecuteAsync<T>(
        Func<int, Task<Result<T>>> action,
        CancellationToken cancellationToken)
    {
        var fleetId = await externalFleetService.ResolveUserFleetIdAsync(User, cancellationToken);
        if (fleetId is null)
            return StatusCode(StatusCodes.Status403Forbidden, new { code = "Fleet.Unassigned", message = "El usuario autenticado no tiene una flota asignada." });

        var result = await action(fleetId.Value);
        if (result.IsFailure)
        {
            return result.DomainError.Type switch
            {
                EErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { code = result.DomainError.Code, message = result.DomainError.Message }),
                EErrorType.NotFound => NotFound(new { code = result.DomainError.Code, message = result.DomainError.Message }),
                EErrorType.Unauthorized => Unauthorized(new { code = result.DomainError.Code, message = result.DomainError.Message }),
                EErrorType.Conflict => Conflict(new { code = result.DomainError.Code, message = result.DomainError.Message }),
                _ => BadRequest(new { code = result.DomainError.Code, message = result.DomainError.Message })
            };
        }

        return Ok(result.Value);
    }
}
