using Fleet.Care.Platform.Shared.Domain.Model.Errors;
namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;

/// <summary>
///     Domain errors of the Incident Management bounded context.
/// </summary>
/// <remarks>
///     Codes match the frontend i18n keys (incident.errors.*) so the client can translate them.
/// </remarks>
public static class IncidentErrors
{
    public static readonly Error VehicleRequired =
        Error.Validation("vehicleRequired", "A vehicle must be selected.");

    public static readonly Error RequiredFields =
        Error.Validation("requiredFields", "Problem type, severity, title and description are required.");

    public static readonly Error TextTooLong =
        Error.Validation("textTooLong", "A text field exceeds the maximum length.");

    public static readonly Error InvalidSeverity =
        Error.Validation("invalidSeverity", "The severity must be low, medium or high.");

    public static readonly Error InvalidIncidentType =
        Error.Validation("invalidIncidentType", "The selected problem type does not exist.");

    public static readonly Error InvalidLocation =
        Error.Validation("invalidLocation", "Latitude and longitude must be provided together and be valid.");

    public static readonly Error InvalidInspection =
        Error.Validation("invalidInspection", "The source inspection does not belong to the vehicle.");

    public static readonly Error InvalidStatus =
        Error.Validation("invalidStatus", "The status must be reported, under_review or resolved.");

    public static readonly Error ResolutionRequired =
        Error.Validation("resolutionRequired", "The applied solution is required to resolve the incident.");

    public static readonly Error InvalidEvidence =
        Error.Validation("invalidEvidence", "The evidence must be a JPG, PNG or WEBP image of at most 2 MB, or an image URL.");

    public static readonly Error VehicleNotFound =
        Error.NotFound("vehicleNotFound", "The vehicle was not found.");

    public static readonly Error IncidentNotFound =
        Error.NotFound("incidentNotFound", "The incident was not found.");

    public static readonly Error EvidenceNotFound =
        Error.NotFound("evidenceNotFound", "The evidence was not found.");

    public static readonly Error VehicleNotInFleet =
        Error.Forbidden("vehicleNotInFleet", "The vehicle belongs to a different fleet.");
}