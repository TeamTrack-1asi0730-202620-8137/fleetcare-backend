using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;

namespace Fleet.Care.Platform.Administration.Application.QueryServices;

public interface IIncidentTypeQueryService
{
    Task<IEnumerable<IncidentType>> Handle(GetAllIncidentTypesQuery query, CancellationToken cancellationToken);
    Task<IncidentType?> Handle(GetIncidentTypeByIdQuery query, CancellationToken cancellationToken);
}
