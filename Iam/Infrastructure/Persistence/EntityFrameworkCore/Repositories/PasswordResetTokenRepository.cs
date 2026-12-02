using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Iam.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
namespace Fleet.Care.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class PasswordResetTokenRepository(AppDbContext context) : BaseRepository<PasswordResetToken>(context), IPasswordResetTokenRepository
{
    public Task<PasswordResetToken?> FindValidByHashAsync(string hash, CancellationToken ct = default) => Context.Set<PasswordResetToken>().FirstOrDefaultAsync(x => x.TokenHash == hash && x.UsedAt == null && x.ExpiresAt > DateTime.UtcNow, ct);
}
