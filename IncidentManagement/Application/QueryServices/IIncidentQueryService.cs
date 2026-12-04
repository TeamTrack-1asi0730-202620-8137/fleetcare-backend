using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.IncidentManagement.Application.QueryServices;

public interface IIncidentQueryService
{
    Task<IEnumerable<Incident>> Handle(GetAllIncidentsQuery query, CancellationToken cancellationToken);
    Task<IEnumerable<Incident>> Handle(GetActiveIncidentsQuery query, CancellationToken cancellationToken);
    Task<Result<IEnumerable<Incident>>> Handle(GetIncidentHistoryByVehicleQuery query,
        CancellationToken cancellationToken);
    Task<Result<Incident>> Handle(GetIncidentByIdQuery query, CancellationToken cancellationToken);
}