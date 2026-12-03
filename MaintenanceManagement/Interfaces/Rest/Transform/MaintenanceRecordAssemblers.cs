using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Resources;

namespace Fleet.Care.Platform.MaintenanceManagement.Interfaces.Rest.Transform;

public static class MaintenanceRecordAssemblers
{
    public static CreateMaintenanceRecordCommand ToCommand(CreateMaintenanceRecordResource resource, int? fleetId = null)
    {
        return new CreateMaintenanceRecordCommand(
            resource.MaintenancePlanId,
            resource.VehicleId,
            resource.MaintenanceType,
            resource.PerformedDate,
            resource.Mileage,
            resource.WorkDescription,
            resource.TotalCost,
            resource.Notes,
            resource.CreatedAt,
            fleetId);
    }

    public static UpdateMaintenanceRecordCommand ToCommand(int id, UpdateMaintenanceRecordResource resource, int? fleetId = null)
    {
        return new UpdateMaintenanceRecordCommand(
            id,
            resource.MaintenancePlanId,
            resource.VehicleId,
            resource.MaintenanceType,
            resource.PerformedDate,
            resource.Mileage,
            resource.WorkDescription,
            resource.TotalCost,
            resource.Notes,
            resource.CreatedAt,
            fleetId);
    }

    public static PatchMaintenanceRecordCommand ToCommand(int id, PatchMaintenanceRecordResource resource, int? fleetId = null)
    {
        return new PatchMaintenanceRecordCommand(
            id,
            resource.MaintenancePlanId,
            resource.VehicleId,
            resource.MaintenanceType,
            resource.PerformedDate,
            resource.Mileage,
            resource.WorkDescription,
            resource.TotalCost,
            resource.Notes,
            resource.CreatedAt,
            fleetId);
    }

    public static MaintenanceRecordResource ToResource(MaintenanceRecord entity)
    {
        return new MaintenanceRecordResource(
            entity.Id,
            entity.MaintenancePlanId,
            entity.VehicleId,
            entity.MaintenanceType,
            entity.PerformedDate,
            entity.Mileage,
            entity.WorkDescription,
            entity.TotalCost,
            entity.Notes,
            entity.CreatedAt);
    }

    public static MaintenanceRecordDetailResource ToResource(MaintenanceRecordDetail detail)
    {
        var record = detail.Record;
        return new MaintenanceRecordDetailResource(
            record.Id,
            record.MaintenancePlanId,
            record.VehicleId,
            record.MaintenanceType,
            record.PerformedDate,
            record.Mileage,
            record.WorkDescription,
            record.Notes,
            detail.Parts.Select(MaintenancePartAssemblers.ToResource),
            detail.PartsCost,
            detail.OtherCosts,
            record.TotalCost,
            record.CreatedAt);
    }

    public static MaintenanceHistoryResource ToHistoryResource(int vehicleId, IEnumerable<MaintenanceRecord> records)
    {
        var list = records.ToList();
        return new MaintenanceHistoryResource(vehicleId, list.Count, list.Sum(r => r.TotalCost),
            list.Select(ToResource));
    }
}
