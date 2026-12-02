using Fleet.Care.Platform.Administration.Application.CommandServices;
using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest;

[ApiController]
[Route("api/v1/drivers")]
[Produces("application/json")]
[Tags("Drivers")]
public class DriverController(IDriverCommandService commandService, IDriverQueryService queryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? FleetId = null, [FromQuery] bool? Active = null,
        CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(new GetAllDriversQuery(FleetId, Active), cancellationToken);
        return Ok(entities.Select(DriverAssemblers.ToResource));
    }

    [HttpGet("{id:int}")] 
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetDriverByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(DriverAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDriverResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(DriverAssemblers.ToCommand(resource), cancellationToken);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, DriverAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")] 
    public async Task<IActionResult> Update(int id, UpdateDriverResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(DriverAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(DriverAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")] 
    public async Task<IActionResult> Patch(int id, PatchDriverResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(DriverAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(DriverAssemblers.ToResource(entity));
    }
}
