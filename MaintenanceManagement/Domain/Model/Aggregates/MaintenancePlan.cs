using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;

/// <summary>
///     A maintenance scheduled for a vehicle by target date (US24) and/or target mileage (US25).
/// </summary>
public class MaintenancePlan : AggregateRoot
{
    protected MaintenancePlan()
    {
    }

    public MaintenancePlan(CreateMaintenancePlanCommand command)
    {
        VehicleId = command.VehicleId;
        RelatedIncidentId = command.RelatedIncidentId;
        MaintenanceType = command.MaintenanceType?.Trim() ?? string.Empty;
        ScheduledDate = command.ScheduledDate;
        TargetMileage = command.TargetMileage;
        Status = MaintenanceStatus.Normalize(command.Status);
        Notes = command.Notes;
        CreatedAt = command.CreatedAt == default ? DateTimeOffset.UtcNow : command.CreatedAt;
        UpdatedAt = command.UpdatedAt == default ? CreatedAt : command.UpdatedAt;
    }

    public int Id { get; private set; }
    public int VehicleId { get; private set; }
    public int? RelatedIncidentId { get; private set; }
    public string MaintenanceType { get; private set; } = string.Empty;
    public DateOnly? ScheduledDate { get; private set; }
    public decimal? TargetMileage { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public bool IsCompleted => Status == MaintenanceStatus.Completed;

    public void Update(UpdateMaintenancePlanCommand command)
    {
        VehicleId = command.VehicleId;
        RelatedIncidentId = command.RelatedIncidentId;
        MaintenanceType = command.MaintenanceType?.Trim() ?? string.Empty;
        ScheduledDate = command.ScheduledDate;
        TargetMileage = command.TargetMileage;
        Status = MaintenanceStatus.Normalize(command.Status);
        Notes = command.Notes;
        if (command.CreatedAt != default) CreatedAt = command.CreatedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Patch(PatchMaintenancePlanCommand command)
    {
        if (command.VehicleId is not null) VehicleId = command.VehicleId.Value;
        if (command.RelatedIncidentId is not null) RelatedIncidentId = command.RelatedIncidentId;
        if (command.MaintenanceType is not null) MaintenanceType = command.MaintenanceType.Trim();
        if (command.ScheduledDate is not null) ScheduledDate = command.ScheduledDate;
        if (command.TargetMileage is not null) TargetMileage = command.TargetMileage;
        if (command.Status is not null) Status = MaintenanceStatus.Normalize(command.Status);
        if (command.Notes is not null) Notes = command.Notes;
        if (command.CreatedAt is not null) CreatedAt = command.CreatedAt.Value;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    ///     Marks the plan as attended once a maintenance record is registered for it (US28).
    /// </summary>
    public void MarkAsCompleted()
    {
        Status = MaintenanceStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    ///     Returns the plan to pending when the maintenance that attended it is removed.
    /// </summary>
    public void Reopen()
    {
        if (!IsCompleted) return;
        Status = MaintenanceStatus.Upcoming;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public bool IsOverdueByDate(DateOnly today)
    {
        return !IsCompleted && ScheduledDate.HasValue && ScheduledDate.Value < today;
    }

    public bool IsOverdueByMileage(decimal? currentMileage)
    {
        return !IsCompleted && TargetMileage.HasValue && currentMileage.HasValue &&
               currentMileage.Value >= TargetMileage.Value;
    }

    /// <summary>
    ///     Resolves the effective status: a pending plan whose target date or mileage was exceeded is overdue (US27).
    /// </summary>
    public string ResolveStatus(DateOnly today, decimal? currentMileage)
    {
        if (IsCompleted) return MaintenanceStatus.Completed;
        return IsOverdueByDate(today) || IsOverdueByMileage(currentMileage)
            ? MaintenanceStatus.Overdue
            : MaintenanceStatus.Upcoming;
    }

    /// <summary>
    ///     Invariants every plan must satisfy (US24 / US25 acceptance criteria).
    /// </summary>
    public Error? Validate()
    {
        if (VehicleId <= 0 || string.IsNullOrWhiteSpace(MaintenanceType)) return MaintenanceErrors.RequiredFields;
        if (!ScheduledDate.HasValue && !TargetMileage.HasValue) return MaintenanceErrors.TargetRequired;
        if (TargetMileage.HasValue && !MaintenanceLimits.IsValidMileage(TargetMileage.Value))
            return MaintenanceErrors.InvalidTargetMileage;
        if (!MaintenanceStatus.IsValid(Status)) return MaintenanceErrors.InvalidStatus;
        if (MaintenanceType.Length > MaintenanceLimits.MaxTypeLength ||
            (Notes?.Length ?? 0) > MaintenanceLimits.MaxNotesLength) return MaintenanceErrors.TooLong;
        return null;
    }

    /// <summary>
    ///     Extra rules that only apply when the plan is being scheduled.
    /// </summary>
    public Error? ValidateScheduling(DateOnly today, decimal? currentMileage)
    {
        if (ScheduledDate.HasValue && ScheduledDate.Value < today) return MaintenanceErrors.PastDate;
        if (TargetMileage.HasValue && currentMileage.HasValue && TargetMileage.Value <= currentMileage.Value)
            return MaintenanceErrors.TargetBelowCurrentMileage;
        return null;
    }
}
