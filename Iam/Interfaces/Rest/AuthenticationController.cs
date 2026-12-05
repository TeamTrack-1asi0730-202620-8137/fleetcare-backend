using System.Security.Claims;
using Fleet.Care.Platform.Iam.Application.CommandServices;
using Fleet.Care.Platform.Iam.Application.QueryServices;
using Fleet.Care.Platform.Iam.Domain.Services;
using Fleet.Care.Platform.Iam.Interfaces.Rest.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Fleet.Care.Platform.Iam.Interfaces.Rest;
[ApiController]
[Route("api/v1/authentication")]
[Produces("application/json")]
// public class AuthenticationController(IAuthenticationService auth, IUserQueryService users) : ControllerBase
public class AuthenticationController(
    IAuthenticationService auth,
    IUserQueryService users,
    IEmailService emailService,
    ILogger<AuthenticationController> logger) : ControllerBase
{
    [AllowAnonymous, HttpPost("sign-in")]
    public async Task<IActionResult> SignIn(SignInResource resource, CancellationToken ct)
        => (await auth.SignInAsync(resource, ct)) is { } result ? Ok(result) : Unauthorized(new { message = "Invalid credentials." });

    // [AllowAnonymous, HttpPost("sign-up")]
    // public async Task<IActionResult> SignUp(SignUpResource resource, CancellationToken ct)
    //     => (await auth.SignUpAsync(resource, ct)) is { } result ? Created("/api/v1/authentication/me", result) : Conflict(new { message = "Username already exists." });

    [AllowAnonymous, HttpPost("sign-up")]
    public async Task<IActionResult> SignUp(
        SignUpResource resource,
        CancellationToken ct)
    {
        var result = await auth.SignUpAsync(resource, ct);

        if (result is null)
        {
            return Conflict(new
            {
                message = "Username already exists."
            });
        }

        try
        {
            await emailService.SendWelcomeEmailAsync(
                result.Username,
                $"{result.FirstName} {result.LastName}",
                ct);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error sending welcome email to {Email}",
                result.Username);
        }

        return Created(
            "/api/v1/authentication/me",
            result);
    }
    
    [Authorize, HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return Unauthorized();
        var user = await users.GetByIdAsync(id, ct);
        return user is null ? Unauthorized() : Ok(UserResource.From(user));
    }

    [AllowAnonymous, HttpPost("password-reset/request")]
    public async Task<IActionResult> RequestReset(PasswordResetRequestResource resource, CancellationToken ct)
    {
        var token = await auth.RequestPasswordResetAsync(resource.Username, ct);
        // Demo-friendly: token is returned because no email provider exists yet.
        return Ok(new { message = "If the account exists, a reset token was generated.", resetToken = token });
    }

    [AllowAnonymous, HttpPost("password-reset/confirm")]
    public async Task<IActionResult> ConfirmReset(PasswordResetConfirmResource resource, CancellationToken ct)
        => await auth.ConfirmPasswordResetAsync(resource.Token, resource.NewPassword, ct) ? Ok(new { message = "Password updated." }) : BadRequest(new { message = "Invalid or expired reset token." });
}
