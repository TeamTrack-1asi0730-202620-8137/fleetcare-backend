using System.Security.Claims;
using Fleet.Care.Platform.FleetManagement.Domain.Repositories;
using Fleet.Care.Platform.Iam.Domain.Repositories;

namespace Fleet.Care.Platform.VehicleOperations.Application.Internal.OutboundServices.ACL;

public record FleetVehicleInfo(int VehicleId, int FleetId, string PlateNumber, string Brand, string Model);

public interface IExternalFleetService
{
    Task<int?> ResolveUserFleetIdAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    int? ResolveUserId(ClaimsPrincipal user);
    Task<FleetVehicleInfo?> FetchVehicleByIdAsync(int vehicleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FleetVehicleInfo>> FetchVehiclesByFleetIdAsync(int fleetId, CancellationToken cancellationToken = default);
}

public class ExternalFleetService(
    IVehicleRepository vehicleRepository,
    IUserRepository userRepository) : IExternalFleetService
{
    public int? ResolveUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? user.FindFirst("sub")?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    public async Task<int?> ResolveUserFleetIdAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var fleetClaim = user.FindFirst("fleetId")?.Value
                         ?? user.FindFirst("fleet_id")?.Value;
        if (int.TryParse(fleetClaim, out var claimFleetId) && claimFleetId > 0)
            return claimFleetId;

        var userId = ResolveUserId(user);
        if (userId is null) return null;

        var appUser = await userRepository.FindByIdAsync(userId.Value, cancellationToken);
        return appUser?.FleetId;
    }

    public async Task<FleetVehicleInfo?> FetchVehicleByIdAsync(int vehicleId, CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null) return null;

        return new FleetVehicleInfo(
            vehicle.Id,
            vehicle.FleetId,
            vehicle.PlateNumber,
            vehicle.Brand,
            vehicle.Model);
    }

    public async Task<IReadOnlyList<FleetVehicleInfo>> FetchVehiclesByFleetIdAsync(int fleetId, CancellationToken cancellationToken = default)
    {
        var allVehicles = await vehicleRepository.ListAsync(cancellationToken);
        return allVehicles
            .Where(v => v.FleetId == fleetId)
            .Select(v => new FleetVehicleInfo(
                v.Id,
                v.FleetId,
                v.PlateNumber,
                v.Brand,
                v.Model))
            .ToList();
    }
}
