using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Care.Platform.Administration.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class DriverRepository(AppDbContext context) : BaseRepository<Driver>(context), IDriverRepository
{
    public async Task<IEnumerable<Driver>> ListFilteredAsNoTrackingAsync(int? fleetId, bool? active,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Driver>().AsNoTracking().AsQueryable();
        if (fleetId.HasValue) query = query.Where(x => x.FleetId == fleetId.Value);
        if (active.HasValue) query = query.Where(x => x.Active == active.Value);
        return await query.ToListAsync(cancellationToken);
    }
}
