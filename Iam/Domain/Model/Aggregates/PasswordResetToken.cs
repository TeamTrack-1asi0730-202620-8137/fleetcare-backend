using Fleet.Care.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Fleet.Care.Platform.Iam.Domain.Model.Aggregates;

public class PasswordResetToken : AggregateRoot
{
    public PasswordResetToken() { }
    public PasswordResetToken(int userId, string tokenHash, DateTime expiresAt)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? UsedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsValid => UsedAt is null && ExpiresAt > DateTime.UtcNow;
    public void MarkUsed() => UsedAt = DateTime.UtcNow;
}
