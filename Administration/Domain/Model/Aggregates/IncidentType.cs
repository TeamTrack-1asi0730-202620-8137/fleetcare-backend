using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Fleet.Care.Platform.Administration.Domain.Model.Aggregates;

public class IncidentType : AggregateRoot
{
    protected IncidentType() { }

    public IncidentType(CreateIncidentTypeCommand command)
    {
        Name = command.Name;
        Detail = command.Detail;
        CreatedAt = command.CreatedAt;
        UpdatedAt = command.UpdatedAt;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Detail { get; private set; } = null;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void Update(UpdateIncidentTypeCommand command)
    {
        Name = command.Name;
        Detail = command.Detail;
        CreatedAt = command.CreatedAt;
        UpdatedAt = command.UpdatedAt;
    }

    public void Patch(PatchIncidentTypeCommand command)
    {
        if (command.Name is not null) Name = command.Name;
        if (command.Detail is not null) Detail = command.Detail;
        if (command.CreatedAt is not null) CreatedAt = command.CreatedAt.Value;
        if (command.UpdatedAt is not null) UpdatedAt = command.UpdatedAt.Value;
    }
}
