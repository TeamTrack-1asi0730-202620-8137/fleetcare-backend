using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Fleet.Care.Platform.VehicleOperations.Domain.Model.Aggregates;
using Fleet.Care.Platform.VehicleOperations.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.VehicleOperations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FuelRecordRepository(AppDbContext context)
    : BaseRepository<FuelRecord>(context), IFuelRecordRepository
{
    public async Task<FuelRecord?> FindLatestByVehicleIdAsync(int vehicleId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<FuelRecord>()
            .AsNoTracking()
            .Where(x => x.VehicleId == vehicleId)
            .OrderByDescending(x => x.FueledAt)
            .ThenByDescending(x => x.Mileage)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<FuelRecord>> ListFilteredByFleetVehiclesAsync(
        IEnumerable<int> allowedVehicleIds,
        int? registeredByUserId = null,
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken cancellationToken = default)
    {
        var ids = allowedVehicleIds.ToList();
        if (ids.Count == 0) return [];

        var query = Context.Set<FuelRecord>()
            .AsNoTracking()
            .Where(x => ids.Contains(x.VehicleId));

        if (registeredByUserId.HasValue)
            query = query.Where(x => x.RegisteredByUserId == registeredByUserId.Value);

        if (from.HasValue)
            query = query.Where(x => x.FueledAt >= from.Value);

        if (to.HasValue)
            query = query.Where(x => x.FueledAt <= to.Value);

        return await query
            .OrderByDescending(x => x.FueledAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
