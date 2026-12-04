using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;

/// <summary>
///     Restricts maintenance data to the fleet managed by the requester (US24 sc.3, US26 sc.3, US32 sc.3).
/// </summary>
/// <remarks>
///     A null fleet (administrator or anonymous call) means no restriction.
/// </remarks>
public class MaintenanceFleetScope(IExternalVehicleService vehicles)
{
    public async Task<Error?> EnsureVehicleAccessAsync(int vehicleId, int? fleetId,
        CancellationToken cancellationToken = default)
    {
        if (vehicleId <= 0) return MaintenanceErrors.RequiredFields;
        var vehicleFleetId = await vehicles.FetchVehicleFleetIdAsync(vehicleId, cancellationToken);
        if (vehicleFleetId is null) return MaintenanceErrors.VehicleNotFound;
        if (fleetId.HasValue && vehicleFleetId.Value != fleetId.Value) return MaintenanceErrors.VehicleNotInFleet;
        return null;
    }

    public async Task<bool> CanAccessAsync(int vehicleId, int? fleetId, CancellationToken cancellationToken = default)
    {
        if (!fleetId.HasValue) return true;
        return await vehicles.FetchVehicleFleetIdAsync(vehicleId, cancellationToken) == fleetId.Value;
    }

    /// <returns>The vehicles of the fleet, or null when no restriction applies.</returns>
    public async Task<IReadOnlyCollection<int>?> ResolveVehicleIdsAsync(int? fleetId,
        CancellationToken cancellationToken = default)
    {
        return fleetId.HasValue ? await vehicles.FetchVehicleIdsByFleetAsync(fleetId.Value, cancellationToken) : null;
    }
}
