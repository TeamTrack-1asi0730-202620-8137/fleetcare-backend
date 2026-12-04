namespace Fleet.Care.Platform.MaintenanceManagement.Domain.Model.ValueObjects;

/// <summary>
///     Business limits shared by the Maintenance Management aggregates.
/// </summary>
public static class MaintenanceLimits
{
    public const decimal MaxMileage = 2_000_000m;
    public const decimal MaxCost = 1_000_000m;
    public const int MaxPartQuantity = 1_000;
    public const int MaxTypeLength = 100;
    public const int MaxNotesLength = 1_000;
    public const int MaxWorkDescriptionLength = 2_000;
    public const int MaxPartNameLength = 150;

    public static bool IsValidMileage(decimal mileage)
    {
        return mileage > 0 && mileage <= MaxMileage;
    }
}
