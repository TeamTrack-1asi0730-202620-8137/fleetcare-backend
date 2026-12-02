using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Queries;

namespace Fleet.Care.Platform.Administration.Application.QueryServices;

public interface IDriverQueryService
{
    Task<IEnumerable<Driver>> Handle(GetAllDriversQuery query, CancellationToken cancellationToken);
    Task<Driver?> Handle(GetDriverByIdQuery query, CancellationToken cancellationToken);
}
