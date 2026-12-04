using Fleet.Care.Platform.IncidentManagement.Application.CommandServices;
using Fleet.Care.Platform.IncidentManagement.Application.QueryServices;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest;

[Authorize]
[ApiController]
[Route("api/v1/incidentEvidences")]
[Produces("application/json")]
[Tags("Incident Evidences")]
public class IncidentEvidenceController(
    IIncidentEvidenceCommandService commandService,
    IIncidentEvidenceQueryService queryService) : ControllerBase
{
    private int? FleetId => User.GetIncidentFleetScope();

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int incidentId, CancellationToken cancellationToken)
    {
        var result = await queryService.Handle(new GetAllIncidentEvidencesQuery(incidentId, FleetId),
            cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(result.Value!.Select(IncidentEvidenceAssemblers.ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await queryService.Handle(new GetIncidentEvidenceByIdQuery(id, FleetId), cancellationToken);
        return result.IsFailure
            ? this.ToIncidentError(result.DomainError)
            : Ok(IncidentEvidenceAssemblers.ToResource(result.Value!));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateIncidentEvidenceResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(IncidentEvidenceAssemblers.ToCommand(resource, FleetId),
            cancellationToken);
        if (result.IsFailure) return this.ToIncidentError(result.DomainError);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, IncidentEvidenceAssemblers.ToResource(entity));
    }
}
