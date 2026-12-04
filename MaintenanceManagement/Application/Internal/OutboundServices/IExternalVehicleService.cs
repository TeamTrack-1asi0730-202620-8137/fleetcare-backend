namespace Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;

/// <summary>
///     Anti-corruption layer towards Fleet Management and Vehicle Operations.
/// </summary>
/// <remarks>
///     Maintenance Management only keeps vehicle IDs; fleet ownership and current mileage come from the other contexts.
/// </remarks>
public interface IExternalVehicleService
{
    /// <returns>The fleet of the vehicle, or null when the vehicle does not exist.</returns>
    Task<int?> FetchVehicleFleetIdAsync(int vehicleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<int>> FetchVehicleIdsByFleetAsync(int fleetId,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Highest mileage known for each vehicle: odometer readings (Vehicle Operations) and performed maintenances.
    /// </summary>
    Task<IReadOnlyDictionary<int, decimal>> FetchCurrentMileagesAsync(IReadOnlyCollection<int> vehicleIds,
        CancellationToken cancellationToken = default);
}
