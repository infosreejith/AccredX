using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AccredX.WebApi.Data;
using Microsoft.IdentityModel.Tokens;

namespace AccredX.WebApi.Auth;

public interface IJwtService
{
    /// <summary>Generates a signed JWT for the given user.</summary>
    (string Token, DateTime ExpiresAt) GenerateToken(AppUser user);
}

public sealed class JwtService(IConfiguration config) : IJwtService
{
    public (string Token, DateTime ExpiresAt) GenerateToken(AppUser user)
    {
        var key         = config["Jwt:Key"]      ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer      = config["Jwt:Issuer"]   ?? "AccredX.WebApi";
        var audience    = config["Jwt:Audience"] ?? "AccredX.App";
        var expiryMins  = int.TryParse(config["Jwt:ExpiryMinutes"], out var m) ? m : 1440;

        var signingKey   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials  = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var expiresAt    = DateTime.UtcNow.AddMinutes(expiryMins);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role,               user.Role),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                      DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                      ClaimValueTypes.Integer64)
        };

        var token = new JwtSecurityToken(
            issuer:             issuer,
            audience:           audience,
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
