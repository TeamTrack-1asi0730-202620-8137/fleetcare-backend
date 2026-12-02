using Fleet.Care.Platform.Administration.Application.QueryServices;
using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;
using Fleet.Care.Platform.Administration.Domain.Repositories;

namespace Fleet.Care.Platform.Administration.Application.Internal.QueryServices;

public class IncidentTypeQueryService(IIncidentTypeRepository repository) : IIncidentTypeQueryService
{
    public async Task<IEnumerable<IncidentType>> Handle(GetAllIncidentTypesQuery query, CancellationToken cancellationToken)
    {
        return await repository.ListAsNoTrackingAsync(cancellationToken);
    }

    public async Task<IncidentType?> Handle(GetIncidentTypeByIdQuery query, CancellationToken cancellationToken)
    {
        return await repository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}
