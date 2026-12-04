using Fleet.Care.Platform.MaintenanceManagement.Application.CommandServices;
using Fleet.Care.Platform.MaintenanceManagement.Application.QueryServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest;

/// <summary>
///     Scheduled maintenances (US24 – US27). Results are limited to the fleet of the authenticated user.
/// </summary>
[ApiController]
[Route("api/v1/maintenancePlans")]
[Produces("application/json")]
[Tags("Maintenance Plans")]
public class MaintenancePlanController(
    IMaintenancePlanCommandService commandService,
    IMaintenancePlanQueryService queryService) : ControllerBase
{
    private int? FleetId => User.GetFleetId();

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? VehicleId = null,
        [FromQuery] int? RelatedIncidentId = null, [FromQuery] string? Status = null,
        [FromQuery] string? MaintenanceType = null, CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(
            new GetAllMaintenancePlansQuery(VehicleId, RelatedIncidentId, Status, MaintenanceType, FleetId),
            cancellationToken);
        return Ok(entities.Select(MaintenancePlanAssemblers.ToResource));
    }

    /// <summary>Upcoming maintenances with vehicle, type and target date or mileage (US26).</summary>
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int? VehicleId = null,
        CancellationToken cancellationToken = default)
    {
        var views = await queryService.Handle(new GetUpcomingMaintenancePlansQuery(VehicleId, FleetId),
            cancellationToken);
        return Ok(views.Select(MaintenancePlanAssemblers.ToResource));
    }

    /// <summary>Maintenances whose target date or target mileage was exceeded (US27).</summary>
    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue([FromQuery] int? VehicleId = null,
        CancellationToken cancellationToken = default)
    {
        var views = await queryService.Handle(new GetOverdueMaintenancePlansQuery(VehicleId, FleetId),
            cancellationToken);
        return Ok(views.Select(MaintenancePlanAssemblers.ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetMaintenancePlanByIdQuery(id, FleetId), cancellationToken);
        return entity is null ? NotFound() : Ok(MaintenancePlanAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMaintenancePlanResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenancePlanAssemblers.ToCommand(resource, FleetId),
            cancellationToken);
        if (result.IsFailure) return this.ToActionResult(result.DomainError);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MaintenancePlanAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMaintenancePlanResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenancePlanAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToActionResult(result.DomainError)
            : Ok(MaintenancePlanAssemblers.ToResource(result.Value!));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchMaintenancePlanResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(MaintenancePlanAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToActionResult(result.DomainError)
            : Ok(MaintenancePlanAssemblers.ToResource(result.Value!));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new DeleteMaintenancePlanCommand(id, FleetId), cancellationToken);
        return result.IsFailure ? this.ToActionResult(result.DomainError) : NoContent();
    }
}
