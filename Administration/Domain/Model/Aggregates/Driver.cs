using Fleet.Care.Platform.Administration.Domain.Model.Commands;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Fleet.Care.Platform.Administration.Domain.Model.Aggregates;

public class Driver : AggregateRoot
{
    protected Driver() { }

    public Driver(CreateDriverCommand command)
    {
        FleetId = command.FleetId;
        FirstName = command.FirstName;
        LastName = command.LastName;
        Email = command.Email;
        Active = command.Active;
        CreatedAt = command.CreatedAt;
        UpdatedAt = command.UpdatedAt;
    }

    public int Id { get; private set; }
    public int FleetId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool Active { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void Update(UpdateDriverCommand command)
    {
        FleetId = command.FleetId;
        FirstName = command.FirstName;
        LastName = command.LastName;
        Email = command.Email;
        Active = command.Active;
        CreatedAt = command.CreatedAt;
        UpdatedAt = command.UpdatedAt;
    }

    public void Patch(PatchDriverCommand command)
    {
        if (command.FleetId is not null) FleetId = command.FleetId.Value;
        if (command.FirstName is not null) FirstName = command.FirstName;
        if (command.LastName is not null) LastName = command.LastName;
        if (command.Email is not null) Email = command.Email;
        if (command.Active is not null) Active = command.Active.Value;
        if (command.CreatedAt is not null) CreatedAt = command.CreatedAt.Value;
        if (command.UpdatedAt is not null) UpdatedAt = command.UpdatedAt.Value;
    }
}
