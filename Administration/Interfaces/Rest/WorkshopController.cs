using Fleet.Care.Platform.Administration.Application.CommandServices;
using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest;

[ApiController]
[Route("api/v1/workshops")]
[Produces("application/json")]
[Tags("Workshops")]
public class WorkshopController(IWorkshopCommandService commandService, IWorkshopQueryService queryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(new GetAllWorkshopsQuery(), cancellationToken);
        return Ok(entities.Select(WorkshopAssemblers.ToResource));
    }

    [HttpGet("{id:int}")] 
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetWorkshopByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(WorkshopAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkshopResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(WorkshopAssemblers.ToCommand(resource), cancellationToken);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, WorkshopAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")] 
    public async Task<IActionResult> Update(int id, UpdateWorkshopResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(WorkshopAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(WorkshopAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")] 
    public async Task<IActionResult> Patch(int id, PatchWorkshopResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(WorkshopAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(WorkshopAssemblers.ToResource(entity));
    }
}
