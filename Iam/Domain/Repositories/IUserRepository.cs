using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Shared.Domain.Repositories;
namespace Fleet.Care.Platform.Iam.Domain.Repositories;
public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> FindByUsernameAsNoTrackingAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
