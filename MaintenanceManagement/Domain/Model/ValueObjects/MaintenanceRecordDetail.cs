using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

/// <summary>
///     A performed maintenance with its replaced parts and cost breakdown (US33).
/// </summary>
public record MaintenanceRecordDetail(MaintenanceRecord Record, IReadOnlyList<MaintenancePart> Parts)
{
    public decimal PartsCost => Parts.Sum(p => p.Subtotal);
    public decimal OtherCosts => Record.TotalCost - PartsCost;
}
