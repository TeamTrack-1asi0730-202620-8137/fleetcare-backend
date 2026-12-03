using Fleet.Care.Platform.FleetManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.MaintenanceManagement.Application.Internal.OutboundServices;
using Fleet.Care.Platform.MaintenanceManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.MaintenanceManagement.Infrastructure.Acl;

/// <summary>
///     Read-only adapter over the Fleet Management and Vehicle Operations tables of the shared database.
/// </summary>
public class ExternalVehicleService(AppDbContext context) : IExternalVehicleService
{
    public async Task<int?> FetchVehicleFleetIdAsync(int vehicleId, CancellationToken cancellationToken = default)
    {
        return await context.Set<Vehicle>().AsNoTracking()
            .Where(v => v.Id == vehicleId)
            .Select(v => (int?)v.FleetId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<int>> FetchVehicleIdsByFleetAsync(int fleetId,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<Vehicle>().AsNoTracking()
            .Where(v => v.FleetId == fleetId)
            .Select(v => v.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> FetchCurrentMileagesAsync(
        IReadOnlyCollection<int> vehicleIds, CancellationToken cancellationToken = default)
    {
        if (vehicleIds.Count == 0) return new Dictionary<int, decimal>();

        var odometer = await context.Set<MileageRecord>().AsNoTracking()
            .Where(m => vehicleIds.Contains(m.VehicleId))
            .GroupBy(m => m.VehicleId)
            .Select(g => new { VehicleId = g.Key, Mileage = g.Max(m => m.Mileage) })
            .ToListAsync(cancellationToken);
        var serviced = await context.Set<MaintenanceRecord>().AsNoTracking()
            .Where(r => vehicleIds.Contains(r.VehicleId))
            .GroupBy(r => r.VehicleId)
            .Select(g => new { VehicleId = g.Key, Mileage = g.Max(r => r.Mileage) })
            .ToListAsync(cancellationToken);

        return odometer.Concat(serviced)
            .GroupBy(x => x.VehicleId)
            .ToDictionary(g => g.Key, g => g.Max(x => x.Mileage));
    }
}
