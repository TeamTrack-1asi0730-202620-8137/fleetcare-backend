using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Transform;

public static class MaintenancePlanAssemblers
{
    public static CreateMaintenancePlanCommand ToCommand(CreateMaintenancePlanResource resource, int? fleetId = null)
    {
        return new CreateMaintenancePlanCommand(
            resource.VehicleId,
            resource.RelatedIncidentId,
            resource.MaintenanceType,
            resource.ScheduledDate,
            resource.TargetMileage,
            resource.Status,
            resource.Notes,
            resource.CreatedAt,
            resource.UpdatedAt,
            fleetId);
    }

    public static UpdateMaintenancePlanCommand ToCommand(int id, UpdateMaintenancePlanResource resource, int? fleetId = null)
    {
        return new UpdateMaintenancePlanCommand(
            id,
            resource.VehicleId,
            resource.RelatedIncidentId,
            resource.MaintenanceType,
            resource.ScheduledDate,
            resource.TargetMileage,
            resource.Status,
            resource.Notes,
            resource.CreatedAt,
            resource.UpdatedAt,
            fleetId);
    }

    public static PatchMaintenancePlanCommand ToCommand(int id, PatchMaintenancePlanResource resource, int? fleetId = null)
    {
        return new PatchMaintenancePlanCommand(
            id,
            resource.VehicleId,
            resource.RelatedIncidentId,
            resource.MaintenanceType,
            resource.ScheduledDate,
            resource.TargetMileage,
            resource.Status,
            resource.Notes,
            resource.CreatedAt,
            resource.UpdatedAt,
            fleetId);
    }

    public static MaintenancePlanResource ToResource(MaintenancePlan entity)
    {
        return new MaintenancePlanResource(
            entity.Id,
            entity.VehicleId,
            entity.RelatedIncidentId,
            entity.MaintenanceType,
            entity.ScheduledDate,
            entity.TargetMileage,
            entity.Status,
            entity.Notes,
            entity.CreatedAt,
            entity.UpdatedAt);
    }

    public static MaintenancePlanStatusResource ToResource(MaintenancePlanStatusView view)
    {
        var plan = view.Plan;
        return new MaintenancePlanStatusResource(
            plan.Id,
            plan.VehicleId,
            plan.RelatedIncidentId,
            plan.MaintenanceType,
            plan.ScheduledDate,
            plan.TargetMileage,
            view.CurrentMileage,
            plan.Status,
            view.EffectiveStatus,
            view.OverdueByDate,
            view.OverdueByMileage,
            plan.Notes);
    }
}
