namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;

public record GetIncidentHistoryByVehicleQuery(int VehicleId, int? FleetId = null);