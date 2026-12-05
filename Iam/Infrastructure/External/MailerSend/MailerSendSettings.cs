namespace Fleet.Care.Platform.Iam.Infrastructure.External.MailerSend;

public class MailerSendSettings
{
    public string BaseUrl { get; set; } = string.Empty;

    public string ApiToken { get; set; } = string.Empty;

    public string FromEmail { get; set; } = string.Empty;

    public string FromName { get; set; } = string.Empty;
}