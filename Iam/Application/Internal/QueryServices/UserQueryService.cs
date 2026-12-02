using Fleet.Care.Platform.Iam.Application.QueryServices;
using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Iam.Domain.Repositories;
namespace Fleet.Care.Platform.Iam.Application.Internal.QueryServices;
public class UserQueryService(IUserRepository users) : IUserQueryService
{
    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) => users.FindByIdAsNoTrackingAsync(id, ct);
    public Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default) => users.ListAsNoTrackingAsync(ct);
}
