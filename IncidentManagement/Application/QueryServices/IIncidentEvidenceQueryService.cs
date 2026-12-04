using Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Queries;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.IncidentManagement.Application.QueryServices;

public interface IIncidentEvidenceQueryService
{
    Task<Result<IEnumerable<IncidentEvidence>>> Handle(GetAllIncidentEvidencesQuery query,
        CancellationToken cancellationToken);
    Task<Result<IncidentEvidence>> Handle(GetIncidentEvidenceByIdQuery query, CancellationToken cancellationToken);
}