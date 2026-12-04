using System.ComponentModel.DataAnnotations;

namespace Fleet.Care.Platform.VehicleOperations.Interfaces.Rest.Resources;

public record CreateFuelRecordResource(
    [Required(ErrorMessage = "El vehículo es obligatorio.")] int? VehicleId,
    int? RegisteredByUserId,
    [Required(ErrorMessage = "El kilometraje del odómetro es obligatorio.")] decimal? Mileage,
    [Required(ErrorMessage = "Los litros son obligatorios.")] decimal? Liters,
    [Required(ErrorMessage = "El costo total es obligatorio.")] decimal? TotalCost,
    [Required(ErrorMessage = "La fecha de abastecimiento es obligatoria.")] DateTimeOffset? FueledAt,
    DateTimeOffset? CreatedAt = null
);
