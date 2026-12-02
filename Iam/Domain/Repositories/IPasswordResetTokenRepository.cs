using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;
namespace Fleet.Care.Platform.Iam.Domain.Repositories;
public interface IPasswordResetTokenRepository : IBaseRepository<PasswordResetToken>
{
    Task<PasswordResetToken?> FindValidByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
}
