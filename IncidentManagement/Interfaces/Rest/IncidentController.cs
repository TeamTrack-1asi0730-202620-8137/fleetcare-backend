using Fleet.Care.Platform.IncidentManagement.Application.CommandServices;
using Fleet.Care.Platform.IncidentManagement.Application.QueryServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest;

/// <summary>
///     Vehicle incidents (US16 – US23). Requires a signed in user.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/incidents")]
[Produces("application/json")]
[Tags("Incidents")]
public class IncidentController(IIncidentCommandService commandService, IIncidentQueryService queryService)
    : ControllerBase
{
    private int? FleetId => User.GetIncidentFleetScope();

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? VehicleId = null, [FromQuery] int? ReportedByUserId = null,
        [FromQuery] string? Status = null, [FromQuery] int? SourceInspectionId = null,
        CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(
            new GetAllIncidentsQuery(VehicleId, ReportedByUserId, Status, SourceInspectionId, FleetId), cancellationToken);
        return Ok(entities.Select(IncidentAssemblers.ToResource));
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken)
    {
        var entities = await queryService.Handle(new GetActiveIncidentsQuery(FleetId), cancellationToken);
        return Ok(entities.Select(IncidentAssemblers.ToResource));
    }
    
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int vehicleId, CancellationToken cancellationToken)
    {
        var result = await queryService.Handle(new GetIncidentHistoryByVehicleQuery(vehicleId, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(result.Value!.Select(IncidentAssemblers.ToResource));
    }
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await queryService.Handle(new GetIncidentByIdQuery(id, FleetId), cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(IncidentAssemblers.ToResource(result.Value!));
    }

    /// <summary>Reports an incident of a vehicle (US16, US18).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(CreateIncidentResource resource, CancellationToken cancellationToken)
    {
        var command = IncidentAssemblers.ToCommand(resource, User.GetIncidentUserId(), FleetId);
        var result = await commandService.Handle(command, cancellationToken);
        if (result.IsFailure) return this.ToIncidentError(result.DomainError);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, IncidentAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateIncidentResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(IncidentAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(IncidentAssemblers.ToResource(result.Value!));
    }
    
    /// <summary>Changes the status (US21) and records the applied solution when resolving (US22).</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "fleet_manager,admin")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeIncidentStatusResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(IncidentAssemblers.ToCommand(id, resource, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(IncidentAssemblers.ToResource(result.Value!));
    }
}
