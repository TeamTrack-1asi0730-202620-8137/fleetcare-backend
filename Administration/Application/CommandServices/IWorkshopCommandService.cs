using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.Administration.Application.CommandServices;

public interface IWorkshopCommandService
{
    Task<Result<Workshop>> Handle(CreateWorkshopCommand command, CancellationToken cancellationToken);
    Task<Workshop?> Handle(UpdateWorkshopCommand command, CancellationToken cancellationToken);
    Task<Workshop?> Handle(PatchWorkshopCommand command, CancellationToken cancellationToken);
}
