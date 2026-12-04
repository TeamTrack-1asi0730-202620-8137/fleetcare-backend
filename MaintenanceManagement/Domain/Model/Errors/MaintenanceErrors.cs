using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;

/// <summary>
///     Domain errors of the Maintenance Management bounded context.
/// </summary>
/// <remarks>
///     Codes match the frontend i18n keys (maintenance.errors.*) so the client can translate them.
/// </remarks>
public static class MaintenanceErrors
{
    public static readonly Error RequiredFields =
        Error.Validation("requiredFields", "Vehicle, maintenance type and the remaining mandatory fields are required.");

    public static readonly Error TargetRequired =
        Error.Validation("targetRequired", "A target date or a target mileage is required.");

    public static readonly Error PastDate =
        Error.Validation("pastDate", "The target date cannot be in the past.");

    public static readonly Error InvalidTargetMileage =
        Error.Validation("invalidTargetMileage", "The target mileage must be greater than 0 and at most 2,000,000 km.");

    public static readonly Error TargetBelowCurrentMileage =
        Error.Validation("targetBelowCurrentMileage", "The target mileage must be greater than the current mileage of the vehicle.");

    public static readonly Error InvalidStatus =
        Error.Validation("invalidStatus", "The maintenance status is not valid.");

    public static readonly Error FutureDate =
        Error.Validation("futureDate", "The performed date cannot be in the future.");

    public static readonly Error InvalidMileage =
        Error.Validation("invalidMileage", "The mileage must be greater than 0 and at most 2,000,000 km.");

    public static readonly Error InvalidCost =
        Error.Validation("invalidCost", "The maintenance cost must be greater than 0.");

    public static readonly Error CostBelowParts =
        Error.Validation("costBelowParts", "The total cost cannot be lower than the cost of the replaced parts.");

    public static readonly Error InvalidPart =
        Error.Validation("invalidPart", "Each part needs a name, a quantity greater than 0 and a unit cost of 0 or more.");

    public static readonly Error TooLong =
        Error.Validation("tooLong", "One of the text fields exceeds its maximum length.");

    public static readonly Error PlanVehicleMismatch =
        Error.Validation("planVehicleMismatch", "The maintenance plan belongs to a different vehicle.");

    public static readonly Error PlanAlreadyCompleted =
        Error.Conflict("planAlreadyCompleted", "The maintenance plan is already completed.");

    public static readonly Error VehicleNotFound =
        Error.NotFound("vehicleNotFound", "The vehicle does not exist.");

    public static readonly Error VehicleNotInFleet =
        Error.Forbidden("vehicleNotInFleet", "The vehicle belongs to a fleet you do not manage.");

    public static readonly Error PlanNotFound =
        Error.NotFound("planNotFound", "The maintenance plan was not found.");

    public static readonly Error RecordNotFound =
        Error.NotFound("notFound", "The maintenance record was not found.");

    public static readonly Error PartNotFound =
        Error.NotFound("partNotFound", "The maintenance part was not found.");
}
