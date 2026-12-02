using System.Text.Json.Serialization;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Fleet.Care.Platform.Iam.Domain.Model.Aggregates;

public class User : AggregateRoot
{
    public User() { }

    public User(string username, string passwordHash, string firstName, string lastName, int? fleetId, string role)
    {
        Username = username.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        FleetId = fleetId;
        Role = string.IsNullOrWhiteSpace(role) ? "fleet_manager" : role.Trim().ToLowerInvariant();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    [JsonIgnore] public string PasswordHash { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public int? FleetId { get; private set; }
    public string Role { get; private set; } = "fleet_manager";
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string firstName, string lastName, int? fleetId, string role, bool isActive)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        FleetId = fleetId;
        Role = role.Trim().ToLowerInvariant();
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }
}
