using Fleet.Care.Platform.Administration.Application.CommandServices;
using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest;

[ApiController]
[Route("api/v1/incidentTypes")]
[Produces("application/json")]
[Tags("Incident Types")]
public class IncidentTypeController(IIncidentTypeCommandService commandService, IIncidentTypeQueryService queryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(new GetAllIncidentTypesQuery(), cancellationToken);
        return Ok(entities.Select(IncidentTypeAssemblers.ToResource));
    }

    [HttpGet("{id:int}")] 
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetIncidentTypeByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(IncidentTypeAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateIncidentTypeResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(IncidentTypeAssemblers.ToCommand(resource), cancellationToken);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, IncidentTypeAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")] 
    public async Task<IActionResult> Update(int id, UpdateIncidentTypeResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(IncidentTypeAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(IncidentTypeAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")] 
    public async Task<IActionResult> Patch(int id, PatchIncidentTypeResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(IncidentTypeAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(IncidentTypeAssemblers.ToResource(entity));
    }
}
