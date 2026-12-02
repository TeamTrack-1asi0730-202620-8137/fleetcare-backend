using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Application.Model;

namespace Fleet.Care.Platform.Administration.Application.CommandServices;

public interface IDriverCommandService
{
    Task<Result<Driver>> Handle(CreateDriverCommand command, CancellationToken cancellationToken);
    Task<Driver?> Handle(UpdateDriverCommand command, CancellationToken cancellationToken);
    Task<Driver?> Handle(PatchDriverCommand command, CancellationToken cancellationToken);
}
