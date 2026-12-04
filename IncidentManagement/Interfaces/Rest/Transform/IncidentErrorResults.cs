using Fleet.Care.Platform.Shared.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;

/// <summary>
///     Maps Incident Management domain errors to HTTP responses with a translatable code.
/// </summary>
public static class IncidentErrorResults
{
    public static IActionResult ToIncidentError(this ControllerBase controller, Error error)
    {
        var body = new { code = error.Code, message = error.Message };
        return error.Type switch
        {
            EErrorType.NotFound => controller.NotFound(body),
            EErrorType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, body),
            _ => controller.BadRequest(body)
        };
    }
}