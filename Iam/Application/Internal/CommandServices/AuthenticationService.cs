using System.Security.Cryptography;
using System.Text;
using Fleet.Care.Platform.Iam.Application.CommandServices;
using Fleet.Care.Platform.Iam.Application.Internal.OutboundServices;
using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Iam.Domain.Repositories;
using Fleet.Care.Platform.Iam.Interfaces.Rest.Resources;
using Fleet.Care.Platform.Shared.Domain.Repositories;

namespace Fleet.Care.Platform.Iam.Application.Internal.CommandServices;

public class AuthenticationService(IUserRepository users, IPasswordResetTokenRepository resetTokens,
    IHashingService hashing, ITokenService tokens, IUnitOfWork unitOfWork) : IAuthenticationService
{
    public async Task<AuthenticatedUserResource?> SignInAsync(SignInResource resource, CancellationToken ct = default)
    {
        var user = await users.FindByUsernameAsNoTrackingAsync(resource.Username.Trim().ToLowerInvariant(), ct);
        if (user is null || !user.IsActive || !hashing.VerifyPassword(resource.Password, user.PasswordHash)) return null;
        return AuthenticatedUserResource.From(user, tokens.GenerateToken(user));
    }

    public async Task<UserResource?> SignUpAsync(SignUpResource resource, CancellationToken ct = default)
    {
        var username = resource.Username.Trim().ToLowerInvariant();
        if (await users.ExistsByUsernameAsync(username, ct)) return null;
        var user = new User(username, hashing.HashPassword(resource.Password), resource.FirstName, resource.LastName, resource.FleetId, resource.Role);
        await users.AddAsync(user, ct);
        await unitOfWork.CompleteAsync(ct);
        return UserResource.From(user);
    }

    public async Task<string?> RequestPasswordResetAsync(string username, CancellationToken ct = default)
    {
        var user = await users.FindByUsernameAsync(username.Trim().ToLowerInvariant(), ct);
        if (user is null || !user.IsActive) return null;
        var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var hash = Sha256(rawToken);
        await resetTokens.AddAsync(new PasswordResetToken(user.Id, hash, DateTime.UtcNow.AddMinutes(30)), ct);
        await unitOfWork.CompleteAsync(ct);
        return rawToken;
    }

    public async Task<bool> ConfirmPasswordResetAsync(string token, string newPassword, CancellationToken ct = default)
    {
        var reset = await resetTokens.FindValidByHashAsync(Sha256(token), ct);
        if (reset is null) return false;
        var user = await users.FindByIdAsync(reset.UserId, ct);
        if (user is null) return false;
        user.UpdatePassword(hashing.HashPassword(newPassword));
        reset.MarkUsed();
        users.Update(user); resetTokens.Update(reset);
        await unitOfWork.CompleteAsync(ct);
        return true;
    }
    private static string Sha256(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
