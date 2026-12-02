using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
namespace Fleet.Care.Platform.Iam.Application.QueryServices;
public interface IUserQueryService
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default);
}
