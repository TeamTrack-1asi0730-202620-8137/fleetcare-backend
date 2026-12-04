using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;

public class Incident : AggregateRoot
{
    private const int TitleMaxLength = 200;
    private const int TextMaxLength = 2000;
    private const int AddressMaxLength = 500;

    protected Incident()
    {
    }

    /// <remarks>Commands must be validated with <see cref="Validate" /> before building the aggregate.</remarks>
    public Incident(CreateIncidentCommand command, DateTimeOffset reportedAt)
    {
        VehicleId = command.VehicleId;
        ReportedByUserId = command.ReportedByUserId;
        SourceInspectionId = command.SourceInspectionId;
        IncidentTypeId = command.IncidentTypeId;
        Severity = command.Severity!;
        Title = command.Title!.Trim();
        Description = command.Description!.Trim();
        Status = IncidentStatus.Reported;
        SetLocation(command.Latitude, command.Longitude, command.Address);
        ReportedAt = reportedAt;
        CreatedAt = reportedAt;
        UpdatedAt = reportedAt;
    }

    public int Id { get; private set; }
    public int VehicleId { get; private set; }
    public int ReportedByUserId { get; private set; }
    public int? SourceInspectionId { get; private set; }

    /// <remarks>Nullable only for incidents reported before the problem type existed.</remarks>
    public int? IncidentTypeId { get; private set; }

    public string Severity { get; private set; } = IncidentSeverity.Medium;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Status { get; private set; } = IncidentStatus.Reported;
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public string? Address { get; private set; }
    public DateTimeOffset ReportedAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public string? Resolution { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>Rules for the data of a report (US16, US18).</summary>
    public static Error? Validate(int vehicleId, int incidentTypeId, string? severity, string? title,
        string? description, decimal? latitude, decimal? longitude, string? address)
    {
        if (vehicleId <= 0) return IncidentErrors.VehicleRequired;
        if (incidentTypeId <= 0 || string.IsNullOrWhiteSpace(severity) || string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
            return IncidentErrors.RequiredFields;
        if (!IncidentSeverity.IsValid(severity)) return IncidentErrors.InvalidSeverity;
        if (title.Trim().Length > TitleMaxLength || description.Trim().Length > TextMaxLength ||
            address?.Trim().Length > AddressMaxLength)
            return IncidentErrors.TextTooLong;
        if (latitude.HasValue != longitude.HasValue || latitude is < -90 or > 90 || longitude is < -180 or > 180)
            return IncidentErrors.InvalidLocation;
        return null;
    }

    public void Update(UpdateIncidentCommand command, DateTimeOffset updatedAt)
    {
        VehicleId = command.VehicleId;
        IncidentTypeId = command.IncidentTypeId;
        Severity = command.Severity!;
        Title = command.Title!.Trim();
        Description = command.Description!.Trim();
        SetLocation(command.Latitude, command.Longitude, command.Address);
        UpdatedAt = updatedAt;
    }

    /// <summary>Changes the follow-up status (US21); resolving requires the applied solution (US22).</summary>
    public Error? ChangeStatus(string? status, string? resolution, DateTimeOffset changedAt)
    {
        if (!IncidentStatus.IsValid(status)) return IncidentErrors.InvalidStatus;

        if (status == IncidentStatus.Resolved)
        {
            var solution = string.IsNullOrWhiteSpace(resolution) ? Resolution : resolution.Trim();
            if (string.IsNullOrWhiteSpace(solution)) return IncidentErrors.ResolutionRequired;
            if (solution?.Length > TextMaxLength) return IncidentErrors.TextTooLong;
            Resolution = solution;
            ResolvedAt ??= changedAt;
        }
        else
        {
            Resolution = null;
            ResolvedAt = null;
        }

        Status = status!;
        UpdatedAt = changedAt;
        return null;
    }

    private void SetLocation(decimal? latitude, decimal? longitude, string? address)
    {
        Latitude = latitude;
        Longitude = longitude;
        Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
    }
}