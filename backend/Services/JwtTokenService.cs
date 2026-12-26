using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FarmRent.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace FarmRent.Api.Services;

public class JwtTokenService
{
    private readonly IConfiguration _config;

    public JwtTokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(User user)
    {
        var key = _config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
        {
            throw new InvalidOperationException("JWT signing key is missing or too short (minimum 32 characters). Configure Jwt:Key via user secrets or the Jwt__Key environment variable.");
        }

        var issuer = _config["Jwt:Issuer"] ?? "FarmRent.Api";
        var audience = _config["Jwt:Audience"] ?? "FarmRent.Frontend";
        var expiryMinutes = _config.GetValue<int?>("Jwt:ExpiryMinutes") ?? 1440;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
