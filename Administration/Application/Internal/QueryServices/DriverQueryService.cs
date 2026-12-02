using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Domain.Repositories;

namespace Fleet.Care.Platform.Administration.Application.Internal.QueryServices;

public class DriverQueryService(IDriverRepository repository) : IDriverQueryService
{
    public async Task<IEnumerable<Driver>> Handle(GetAllDriversQuery query, CancellationToken cancellationToken)
    {
        return await repository.ListFilteredAsNoTrackingAsync(query.FleetId, query.Active, cancellationToken);
    }

    public async Task<Driver?> Handle(GetDriverByIdQuery query, CancellationToken cancellationToken)
    {
        return await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}
