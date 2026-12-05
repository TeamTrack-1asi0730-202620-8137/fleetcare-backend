namespace Fleet.Care.Platform.Iam.Domain.Services;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(
        string email,
        string name,
        CancellationToken ct = default);
}