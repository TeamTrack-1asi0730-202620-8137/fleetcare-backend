namespace Fleet.Care.Platform.IncidentManagement.Application.Internal.OutboundServices;

/// <summary>
///     Anti-corruption layer towards Fleet Management, Administration and Inspection Management.
/// </summary>
public interface IExternalIncidentDataService
{
    /// <returns>The fleet of the vehicle, or null when the vehicle does not exist.</returns>
    Task<int?> FetchVehicleFleetIdAsync(int vehicleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<int>> FetchVehicleIdsByFleetAsync(int fleetId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsIncidentTypeAsync(int incidentTypeId, CancellationToken cancellationToken = default);

    Task<bool> InspectionBelongsToVehicleAsync(int inspectionId, int vehicleId,
        CancellationToken cancellationToken = default);
}