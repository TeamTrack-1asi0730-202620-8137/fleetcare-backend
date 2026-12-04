using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;

/// <remarks>
///     A null fleet (administrator) means no restriction.
/// </remarks>
public class IncidentFleetScope(IExternalIncidentDataService externalData)
{
    public async Task<Error?> EnsureVehicleAccessAsync(int vehicleId, int? fleetId,
        CancellationToken cancellationToken = default)
    {
        var vehicleFleetId = await externalData.FetchVehicleFleetIdAsync(vehicleId, cancellationToken);
        if (vehicleFleetId is null) return IncidentErrors.VehicleNotFound;
        if (fleetId.HasValue && vehicleFleetId.Value != fleetId.Value) return IncidentErrors.VehicleNotInFleet;
        return null;
    }

    /// <returns>The vehicles of the fleet, or null when no restriction applies.</returns>
    public async Task<IReadOnlyCollection<int>?> ResolveVehicleIdsAsync(int? fleetId,
        CancellationToken cancellationToken = default)
    {
        return fleetId.HasValue
            ? await externalData.FetchVehicleIdsByFleetAsync(fleetId.Value, cancellationToken)
            : null;
    }
}