using Fleet.Care.Platform.IncidentManagement.Domain.Model.Commands;
using Fleet.Care.Platform.IncidentManagement.Domain.Model.Errors;
using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;
using Fleet.Care.Platform.Shared.Domain.Model.Errors;

namespace Fleet.Care.Platform.IncidentManagement.Domain.Model.Aggregates;

public class IncidentEvidence : AggregateRoot
{
    private const int DescriptionMaxLength = 500;
    private const int UrlMaxLength = 1000;

    /// <summary>A 2 MB image encoded as a base64 data URL.</summary>
    private const int DataUrlMaxLength = 2_800_000;

    private static readonly string[] ImagePrefixes =
        ["data:image/jpeg;base64,", "data:image/png;base64,", "data:image/webp;base64,"];

    protected IncidentEvidence()
    {
    }

    /// <remarks>Commands must be validated with <see cref="Validate" /> before building the aggregate.</remarks>
    public IncidentEvidence(CreateIncidentEvidenceCommand command, DateTimeOffset createdAt)
    {
        IncidentId = command.IncidentId;
        FileUrl = command.FileUrl!.Trim();
        Description = string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim();
        CreatedAt = createdAt;
    }

    public int Id { get; private set; }
    public int IncidentId { get; private set; }
    
    public string FileUrl { get; private set; } = string.Empty;

    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    
    public static Error? Validate(string? fileUrl, string? description)
    {
        if (description?.Trim().Length > DescriptionMaxLength) return IncidentErrors.TextTooLong;
        var value = fileUrl?.Trim();
        if (string.IsNullOrEmpty(value)) return IncidentErrors.InvalidEvidence;
        if (IsImageDataUrl(value) || IsWebUrl(value)) return null;
        return IncidentErrors.InvalidEvidence;
    }

    private static bool IsImageDataUrl(string value)
    {
        if (value.Length > DataUrlMaxLength) return false;
        var prefix = ImagePrefixes.FirstOrDefault(p => value.StartsWith(p, StringComparison.Ordinal));
        if (prefix is null || value.Length == prefix.Length) return false;
        var payload = value.AsSpan(prefix.Length);
        return Convert.TryFromBase64Chars(payload, new byte[payload.Length], out _);
    }

    private static bool IsWebUrl(string value)
    {
        return value.Length <= UrlMaxLength && Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}