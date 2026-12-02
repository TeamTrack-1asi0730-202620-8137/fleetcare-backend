using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
namespace Fleet.Care.Platform.Iam.Interfaces.Rest.Resources;
public record SignInResource(string Username, string Password);
public record SignUpResource(string Username, string Password, string FirstName, string LastName, int? FleetId = null, string Role = "fleet_manager");
public record PasswordResetRequestResource(string Username);
public record PasswordResetConfirmResource(string Token, string NewPassword);
public record UserResource(int Id, string Username, string FirstName, string LastName, int? FleetId, string Role, bool IsActive)
{
    public static UserResource From(User u) => new(u.Id, u.Username, u.FirstName, u.LastName, u.FleetId, u.Role, u.IsActive);
}
public record AuthenticatedUserResource(int Id, string Username, string FirstName, string LastName, int? FleetId, string Role, bool IsActive, string Token)
{
    public static AuthenticatedUserResource From(User u, string token) => new(u.Id, u.Username, u.FirstName, u.LastName, u.FleetId, u.Role, u.IsActive, token);
}
