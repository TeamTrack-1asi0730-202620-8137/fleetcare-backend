using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Iam.Domain.Repositories;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Fleet.Care.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
namespace Fleet.Care.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
public class UserRepository(AppDbContext context) : BaseRepository<User>(context), IUserRepository
{
    public Task<User?> FindByUsernameAsync(string username, CancellationToken ct = default) => Context.Set<User>().FirstOrDefaultAsync(x => x.Username == username, ct);
    public Task<User?> FindByUsernameAsNoTrackingAsync(string username, CancellationToken ct = default) => Context.Set<User>().AsNoTracking().FirstOrDefaultAsync(x => x.Username == username, ct);
    public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) => Context.Set<User>().AnyAsync(x => x.Username == username, ct);
}
