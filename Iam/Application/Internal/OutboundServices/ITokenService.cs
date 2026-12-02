using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
namespace Fleet.Care.Platform.Iam.Application.Internal.OutboundServices;
public interface ITokenService { string GenerateToken(User user); }
