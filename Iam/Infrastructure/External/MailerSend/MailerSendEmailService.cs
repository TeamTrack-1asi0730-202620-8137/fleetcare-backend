using System.Net.Http.Headers;
using Fleet.Care.Platform.Iam.Domain.Services;
using Microsoft.Extensions.Options;

namespace Fleet.Care.Platform.Iam.Infrastructure.External.MailerSend;

public class MailerSendEmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly MailerSendSettings _settings;
    private readonly ILogger<MailerSendEmailService> _logger;

    public MailerSendEmailService(
        HttpClient httpClient,
        IOptions<MailerSendSettings> options,
        ILogger<MailerSendEmailService> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendWelcomeEmailAsync(
        string email,
        string name,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            from = new
            {
                email = _settings.FromEmail,
                name = _settings.FromName
            },
            to = new[]
            {
                new
                {
                    email,
                    name
                }
            },
            subject = "Bienvenido a FleetCare",
            text = $"Hola {name}, tu cuenta de FleetCare ha sido creada correctamente.",
            html = $"""
                    <h2>Bienvenido a FleetCare</h2>
                    <p>Hola {name},</p>
                    <p>Tu cuenta de FleetCare ha sido creada correctamente.</p>
                    <p>Ya puedes ingresar a la plataforma utilizando tu correo registrado.</p>
                    """
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/v1/email");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _settings.ApiToken);

        request.Content = JsonContent.Create(payload);

        var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseContent =
                await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogError(
                "MailerSend returned status {StatusCode}. Response: {Response}",
                response.StatusCode,
                responseContent);

            response.EnsureSuccessStatusCode();
        }
    }
}