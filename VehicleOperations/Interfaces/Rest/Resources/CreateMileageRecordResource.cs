using System.ComponentModel.DataAnnotations;

namespace Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;

public record CreateMileageRecordResource(
    [Required(ErrorMessage = "El vehículo es obligatorio.")] int? VehicleId,
    int? RegisteredByUserId,
    [Required(ErrorMessage = "El kilometraje es obligatorio.")] decimal? Mileage,
    [Required(ErrorMessage = "La fecha de registro es obligatoria.")] DateTimeOffset? RecordedAt,
    DateTimeOffset? CreatedAt = null
);
