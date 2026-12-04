using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Fleet.Care.Platform.VehicleOperations.Application.CommandServices;
using Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;
using Fleet.Care.Platform.VehicleOperations.Application.QueryServices;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Queries;
using Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;
using Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.VehicleOperations.Interfaces.Rest;

[ApiController]
[Authorize]
[Route("api/v1/fuelRecords")]
[Produces("application/json")]
[Tags("Fuel Records")]
public class FuelRecordController(
    IFuelRecordCommandService commandService,
    IFuelRecordQueryService queryService,
    IExternalFleetService externalFleetService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? vehicleId = null,
        [FromQuery] int? registeredByUserId = null,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var fleetId = await externalFleetService.ResolveUserFleetIdAsync(User, cancellationToken);
        if (fleetId is null)
            return StatusCode(StatusCodes.Status403Forbidden, new { code = "Fleet.Unassigned", message = "El usuario autenticado no tiene una flota asignada." });

        var result = await queryService.Handle(
            new GetAllFuelRecordsQuery(vehicleId, registeredByUserId, from, to),
            fleetId.Value,
            cancellationToken);

        if (result.IsFailure) return MapDomainError(result.DomainError);

        return Ok(result.Value!.Select(FuelRecordAssemblers.ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetFuelRecordByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(FuelRecordAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFuelRecordResource resource, CancellationToken cancellationToken)
    {
        var fleetId = await externalFleetService.ResolveUserFleetIdAsync(User, cancellationToken);
        if (fleetId is null)
            return StatusCode(StatusCodes.Status403Forbidden, new { code = "Fleet.Unassigned", message = "El usuario autenticado no tiene una flota asignada." });

        var currentUserId = externalFleetService.ResolveUserId(User) ?? 0;
        var command = FuelRecordAssemblers.ToCommand(resource, currentUserId);
        var result = await commandService.Handle(command, fleetId.Value, cancellationToken);

        if (result.IsFailure) return MapDomainError(result.DomainError);

        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, FuelRecordAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFuelRecordResource resource,
        CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(FuelRecordAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(FuelRecordAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchFuelRecordResource resource,
        CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(FuelRecordAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(FuelRecordAssemblers.ToResource(entity));
    }

    private IActionResult MapDomainError(Error error) => error.Type switch
    {
        EErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { code = error.Code, message = error.Message }),
        EErrorType.NotFound => NotFound(new { code = error.Code, message = error.Message }),
        EErrorType.Unauthorized => Unauthorized(new { code = error.Code, message = error.Message }),
        EErrorType.Conflict => Conflict(new { code = error.Code, message = error.Message }),
        _ => BadRequest(new { code = error.Code, message = error.Message })
    };
}
