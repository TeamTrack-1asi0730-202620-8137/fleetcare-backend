namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Queries;

/// <summary>
///     Works, parts, notes and costs of one performed maintenance (US33).
/// </summary>
public record GetMaintenanceRecordDetailQuery(int Id, int? FleetId = null);
