using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;

namespace Fleet.Care.Platform.Administration.Application.QueryServices;

public interface IWorkshopQueryService
{
    Task<IEnumerable<Workshop>> Handle(GetAllWorkshopsQuery query, CancellationToken cancellationToken);
    Task<Workshop?> Handle(GetWorkshopByIdQuery query, CancellationToken cancellationToken);
}
