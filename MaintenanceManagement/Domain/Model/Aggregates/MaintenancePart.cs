using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Commands;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;

/// <summary>
///     A spare part replaced during a maintenance (US30).
/// </summary>
public class MaintenancePart : AggregateRoot
{
    protected MaintenancePart()
    {
    }

    public MaintenancePart(CreateMaintenancePartCommand command)
    {
        MaintenanceRecordId = command.MaintenanceRecordId;
        Name = command.Name?.Trim() ?? string.Empty;
        Quantity = command.Quantity;
        UnitCost = command.UnitCost;
    }

    public int Id { get; private set; }
    public int MaintenanceRecordId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitCost { get; private set; }

    public decimal Subtotal => Quantity * UnitCost;

    public void Update(UpdateMaintenancePartCommand command)
    {
        MaintenanceRecordId = command.MaintenanceRecordId;
        Name = command.Name?.Trim() ?? string.Empty;
        Quantity = command.Quantity;
        UnitCost = command.UnitCost;
    }

    public void Patch(PatchMaintenancePartCommand command)
    {
        if (command.MaintenanceRecordId is not null) MaintenanceRecordId = command.MaintenanceRecordId.Value;
        if (command.Name is not null) Name = command.Name.Trim();
        if (command.Quantity is not null) Quantity = command.Quantity.Value;
        if (command.UnitCost is not null) UnitCost = command.UnitCost.Value;
    }

    public Error? Validate()
    {
        if (MaintenanceRecordId <= 0) return MaintenanceErrors.RequiredFields;
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > MaintenanceLimits.MaxPartNameLength ||
            Quantity <= 0 || Quantity > MaintenanceLimits.MaxPartQuantity ||
            UnitCost < 0 || UnitCost > MaintenanceLimits.MaxCost) return MaintenanceErrors.InvalidPart;
        return null;
    }
}
