using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.Administration.Domain.Repositories;

public interface IDriverRepository : IBaseRepository<Driver>
{
    Task<IEnumerable<Driver>> ListFilteredAsNoTrackingAsync(int? fleetId, bool? active,
        CancellationToken cancellationToken = default);
}
