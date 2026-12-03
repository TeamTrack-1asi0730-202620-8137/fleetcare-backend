using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;

/// <summary>
///     A maintenance performed on a vehicle: works (US29), cost (US31) and, through its parts, replaced components (US30).
/// </summary>
public class MaintenanceRecord : AggregateRoot
{
    protected MaintenanceRecord()
    {
    }

    public MaintenanceRecord(CreateMaintenanceRecordCommand command)
    {
        MaintenancePlanId = command.MaintenancePlanId;
        VehicleId = command.VehicleId;
        MaintenanceType = command.MaintenanceType?.Trim() ?? string.Empty;
        PerformedDate = command.PerformedDate;
        Mileage = command.Mileage;
        WorkDescription = command.WorkDescription?.Trim() ?? string.Empty;
        TotalCost = command.TotalCost;
        Notes = command.Notes;
        CreatedAt = command.CreatedAt == default ? DateTimeOffset.UtcNow : command.CreatedAt;
    }

    public int Id { get; private set; }
    public int? MaintenancePlanId { get; private set; }
    public int VehicleId { get; private set; }
    public string MaintenanceType { get; private set; } = string.Empty;
    public DateOnly PerformedDate { get; private set; }
    public decimal Mileage { get; private set; }
    public string WorkDescription { get; private set; } = string.Empty;
    public decimal TotalCost { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void Update(UpdateMaintenanceRecordCommand command)
    {
        MaintenancePlanId = command.MaintenancePlanId;
        VehicleId = command.VehicleId;
        MaintenanceType = command.MaintenanceType?.Trim() ?? string.Empty;
        PerformedDate = command.PerformedDate;
        Mileage = command.Mileage;
        WorkDescription = command.WorkDescription?.Trim() ?? string.Empty;
        TotalCost = command.TotalCost;
        Notes = command.Notes;
        if (command.CreatedAt != default) CreatedAt = command.CreatedAt;
    }

    public void Patch(PatchMaintenanceRecordCommand command)
    {
        if (command.MaintenancePlanId is not null) MaintenancePlanId = command.MaintenancePlanId;
        if (command.VehicleId is not null) VehicleId = command.VehicleId.Value;
        if (command.MaintenanceType is not null) MaintenanceType = command.MaintenanceType.Trim();
        if (command.PerformedDate is not null) PerformedDate = command.PerformedDate.Value;
        if (command.Mileage is not null) Mileage = command.Mileage.Value;
        if (command.WorkDescription is not null) WorkDescription = command.WorkDescription.Trim();
        if (command.TotalCost is not null) TotalCost = command.TotalCost.Value;
        if (command.Notes is not null) Notes = command.Notes;
        if (command.CreatedAt is not null) CreatedAt = command.CreatedAt.Value;
    }

    /// <summary>
    ///     Invariants of a performed maintenance (US28 / US29 / US31 acceptance criteria).
    /// </summary>
    /// <param name="today">Current date, used to reject future performed dates.</param>
    /// <param name="partsCost">Sum of the registered parts; the total cost cannot be lower.</param>
    public Error? Validate(DateOnly today, decimal partsCost = 0)
    {
        if (VehicleId <= 0 || string.IsNullOrWhiteSpace(MaintenanceType) || PerformedDate == default ||
            string.IsNullOrWhiteSpace(WorkDescription)) return MaintenanceErrors.RequiredFields;
        if (PerformedDate > today) return MaintenanceErrors.FutureDate;
        if (!MaintenanceLimits.IsValidMileage(Mileage)) return MaintenanceErrors.InvalidMileage;
        if (TotalCost <= 0 || TotalCost > MaintenanceLimits.MaxCost) return MaintenanceErrors.InvalidCost;
        if (TotalCost < partsCost) return MaintenanceErrors.CostBelowParts;
        if (MaintenanceType.Length > MaintenanceLimits.MaxTypeLength ||
            WorkDescription.Length > MaintenanceLimits.MaxWorkDescriptionLength ||
            (Notes?.Length ?? 0) > MaintenanceLimits.MaxNotesLength) return MaintenanceErrors.TooLong;
        return null;
    }
}
