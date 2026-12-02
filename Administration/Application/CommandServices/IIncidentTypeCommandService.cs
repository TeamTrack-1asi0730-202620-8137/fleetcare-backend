using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.Administration.Application.CommandServices;

public interface IIncidentTypeCommandService
{
    Task<Result<IncidentType>> Handle(CreateIncidentTypeCommand command, CancellationToken cancellationToken);
    Task<IncidentType?> Handle(UpdateIncidentTypeCommand command, CancellationToken cancellationToken);
    Task<IncidentType?> Handle(PatchIncidentTypeCommand command, CancellationToken cancellationToken);
}
