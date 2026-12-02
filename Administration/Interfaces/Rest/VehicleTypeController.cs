using Fleet.Care.Platform.Administration.Application.CommandServices;
using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Resources;
using Fleet.Care.Platform.Administration.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.Administration.Interfaces.Rest;

[ApiController]
[Route("api/v1/vehicleTypes")]
[Produces("application/json")]
[Tags("Vehicle Types")]
public class VehicleTypeController(IVehicleTypeCommandService commandService, IVehicleTypeQueryService queryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var entities = await queryService.Handle(new GetAllVehicleTypesQuery(), cancellationToken);
        return Ok(entities.Select(VehicleTypeAssemblers.ToResource));
    }

    [HttpGet("{id:int}")] 
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetVehicleTypeByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(VehicleTypeAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateVehicleTypeResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(VehicleTypeAssemblers.ToCommand(resource), cancellationToken);
        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, VehicleTypeAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")] 
    public async Task<IActionResult> Update(int id, UpdateVehicleTypeResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(VehicleTypeAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(VehicleTypeAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")] 
    public async Task<IActionResult> Patch(int id, PatchVehicleTypeResource resource, CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(VehicleTypeAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(VehicleTypeAssemblers.ToResource(entity));
    }
}
