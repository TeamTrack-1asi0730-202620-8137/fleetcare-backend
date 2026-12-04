using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.IncidentManagement.Interfaces.Rest.Transform;

public static class IncidentAssemblers
{
    public static CreateIncidentCommand ToCommand(CreateIncidentResource resource, int reportedByUserId,
        int? fleetId)
    {
        return new CreateIncidentCommand(
            resource.VehicleId,
            reportedByUserId,
            resource.SourceInspectionId,
            resource.IncidentTypeId,
            resource.Severity,
            resource.Title,
            resource.Description,
            resource.Latitude,
            resource.Longitude,
            resource.Address,
            fleetId);
    }

    public static UpdateIncidentCommand ToCommand(int id, UpdateIncidentResource resource, int? fleetId)
    {
        return new UpdateIncidentCommand(
            id,
            resource.VehicleId,
            resource.IncidentTypeId,
            resource.Severity,
            resource.Title,
            resource.Description,
            resource.Latitude,
            resource.Longitude,
            resource.Address,
            fleetId);
    }

    public static ChangeIncidentStatusCommand ToCommand(int id, ChangeIncidentStatusResource resource, int? fleetId)
    {
        return new ChangeIncidentStatusCommand(id, resource.Status, resource.Resolution, fleetId);
    }

    public static IncidentResource ToResource(Incident entity)
    {
        return new IncidentResource(
            entity.Id,
            entity.VehicleId,
            entity.ReportedByUserId,
            entity.SourceInspectionId,
            entity.IncidentTypeId,
            entity.Severity,
            entity.Title,
            entity.Description,
            entity.Status,
            entity.Latitude,
            entity.Longitude,
            entity.Address,
            entity.ReportedAt,
            entity.ResolvedAt,
            entity.Resolution,
            entity.CreatedAt,
            entity.UpdatedAt);
    }
}