using Fleet.Care.Platform.MaintenanceManagement.Application.CommandServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest;

/// <summary>
///     Performed maintenances (US28, US29, US31 – US33). Results are limited to the fleet of the authenticated user.
/// </summary>
[ApiController]
[Route("api/v1/maintenanceRecords")]
[Produces("application/json")]
[Tags("Maintenance Records")]
public class MaintenanceRecordController(
    IMaintenanceRecordCommandService commandService,
    IMaintenanceRecordQueryService queryService) : ControllerBase
{
    private int? FleetId => User.GetFleetId();

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? MaintenancePlanId = null,
        [FromQuery] int? VehicleId = null, [FromQuery] string? MaintenanceType = null,
        CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(
            new GetAllMaintenanceRecordsQuery(MaintenancePlanId, VehicleId, MaintenanceType, FleetId),
            cancellationToken);
        return Ok(entities.Select(MaintenanceRecordAssemblers.ToResource));
    }

    /// <summary>Maintenance history of a vehicle with date, mileage, type and cost (US32).</summary>
    [HttpGet("history/{vehicleId:int}")]
    public async Task<IActionResult> GetHistory(int vehicleId, CancellationToken cancellationToken)
    {
        var records = await queryService.Handle(new GetMaintenanceHistoryByVehicleQuery(vehicleId, FleetId),
            cancellationToken);
        return records is null
            ? NotFound(new { code = "vehicleNotFound", message = "The vehicle was not found in your fleet." })
            : Ok(MaintenanceRecordAssemblers.ToHistoryResource(vehicleId, records));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetMaintenanceRecordByIdQuery(id, FleetId), cancellationToken);
        return entity is null ? NotFound() : Ok(MaintenanceRecordAssemblers.ToResource(entity));
    }

    /// <summary>Works, parts, notes and costs of a performed maintenance (US33).</summary>
    [HttpGet("{id:int}/detail")]
    public async Task<IActionResult> GetDetail(int id, CancellationToken cancellationToken)
    {
        var detail = await queryService.Handle(new GetMaintenanceRecordDetailQuery(id, FleetId), cancellationToken);
        return detail is null
            ? NotFound(new { code = "notFound", message = "The maintenance record was not found." })
            : Ok(MaintenanceRecordAssemblers.ToResource(detail));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMaintenanceRecordResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenanceRecordAssemblers.ToCommand(resource, FleetId),
            cancellationToken);
        if (result.IsFailure) return this.ToActionResult(result.DomainError);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MaintenanceRecordAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMaintenanceRecordResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenanceRecordAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToActionResult(result.DomainError)
            : Ok(MaintenanceRecordAssemblers.ToResource(result.Value!));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchMaintenanceRecordResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenanceRecordAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToActionResult(result.DomainError)
            : Ok(MaintenanceRecordAssemblers.ToResource(result.Value!));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new DeleteMaintenanceRecordCommand(id, FleetId), cancellationToken);
        return result.IsFailure ? this.ToActionResult(result.DomainError) : NoContent();
    }
}
