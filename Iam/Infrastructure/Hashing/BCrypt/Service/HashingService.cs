using Fleet.Care.Platform.Iam.Application.Internal.OutboundServices;
using BCryptNet = BCrypt.Net.BCrypt;
namespace Fleet.Care.Platform.Iam.Infrastructure.Hashing.BCrypt.Service;
public class HashingService : IHashingService
{
    public string HashPassword(string password) => BCryptNet.HashPassword(password);
    public bool VerifyPassword(string password, string hash) => BCryptNet.Verify(password, hash);
}
