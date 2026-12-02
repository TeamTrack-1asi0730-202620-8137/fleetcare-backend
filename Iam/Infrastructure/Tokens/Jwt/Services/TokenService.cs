using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Fleet.Care.Platform.Iam.Application.Internal.OutboundServices;
using Fleet.Care.Platform.Iam.Domain.Model.Aggregates;
using Fleet.Care.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace Fleet.Care.Platform.Iam.Infrastructure.Tokens.Jwt.Services;
public class TokenService(IOptions<TokenSettings> settings) : ITokenService
{
    public string GenerateToken(User user)
    {
        var secret = settings.Value.Secret;
        if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32) throw new InvalidOperationException("TokenSettings:Secret must contain at least 32 characters.");
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("fleetId", user.FleetId?.ToString() ?? string.Empty)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var jwt = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(12), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
