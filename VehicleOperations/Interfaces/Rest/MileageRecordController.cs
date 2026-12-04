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
[Route("api/v1/mileageRecords")]
[Produces("application/json")]
[Tags("Mileage Records")]
public class MileageRecordController(
    IMileageRecordCommandService commandService,
    IMileageRecordQueryService queryService,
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
            new GetAllMileageRecordsQuery(vehicleId, registeredByUserId, from, to),
            fleetId.Value,
            cancellationToken);

        if (result.IsFailure) return MapDomainError(result.DomainError);

        return Ok(result.Value!.Select(MileageRecordAssemblers.ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var entity = await queryService.Handle(new GetMileageRecordByIdQuery(id), cancellationToken);
        return entity is null ? NotFound() : Ok(MileageRecordAssemblers.ToResource(entity));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMileageRecordResource resource, CancellationToken cancellationToken)
    {
        var fleetId = await externalFleetService.ResolveUserFleetIdAsync(User, cancellationToken);
        if (fleetId is null)
            return StatusCode(StatusCodes.Status403Forbidden, new { code = "Fleet.Unassigned", message = "El usuario autenticado no tiene una flota asignada." });

        var currentUserId = externalFleetService.ResolveUserId(User) ?? 0;
        var command = MileageRecordAssemblers.ToCommand(resource, currentUserId);
        var result = await commandService.Handle(command, fleetId.Value, cancellationToken);

        if (result.IsFailure) return MapDomainError(result.DomainError);

        var entity = result.Value!;
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, MileageRecordAssemblers.ToResource(entity));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMileageRecordResource resource,
        CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(MileageRecordAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(MileageRecordAssemblers.ToResource(entity));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, PatchMileageRecordResource resource,
        CancellationToken cancellationToken)
    {
        var entity = await commandService.Handle(MileageRecordAssemblers.ToCommand(id, resource), cancellationToken);
        return entity is null ? NotFound() : Ok(MileageRecordAssemblers.ToResource(entity));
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
