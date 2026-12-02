using Fleet.Care.Platform.Administration.Application.CommandServices;
using Fleet.Care.Platform.Administration.Domain.Model.Aggregates;
using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Administration.Domain.Repositories;
using Fleet.Care.Platform.Shared.Application.Model;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.Administration.Application.Internal.CommandServices;

public class IncidentTypeCommandService(IIncidentTypeRepository repository, IUnitOfWork unitOfWork) : IIncidentTypeCommandService
{
    public async Task<Result<IncidentType>> Handle(CreateIncidentTypeCommand command, CancellationToken cancellationToken)
    {
        var entity = new IncidentType(command);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<IncidentType>.Success(entity);
    }

    public async Task<IncidentType?> Handle(UpdateIncidentTypeCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Update(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }

    public async Task<IncidentType?> Handle(PatchIncidentTypeCommand command, CancellationToken cancellationToken)
    {
        var entity = await repository.FindByIdAsync(command.Id, cancellationToken);
        if (entity is null) return null;
        entity.Patch(command);
        repository.Update(entity);
        await unitOfWork.CompleteAsync(cancellationToken);
        return entity;
    }
}
