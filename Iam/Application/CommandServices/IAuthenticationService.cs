using Fleet.Care.Platform.Iam.Interfaces.Rest.Resources;
namespace Fleet.Care.Platform.Iam.Application.CommandServices;
public interface IAuthenticationService
{
    Task<AuthenticatedUserResource?> SignInAsync(SignInResource resource, CancellationToken cancellationToken = default);
    Task<UserResource?> SignUpAsync(SignUpResource resource, CancellationToken cancellationToken = default);
    Task<string?> RequestPasswordResetAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> ConfirmPasswordResetAsync(string token, string newPassword, CancellationToken cancellationToken = default);
}
