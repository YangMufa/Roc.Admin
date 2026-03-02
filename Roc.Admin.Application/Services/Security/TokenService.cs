using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Roc.Admin.Application.IServices;
using Roc.Admin.Domain.Entities;
using Roc.Admin.Infrastructure;

namespace Roc.Admin.Application.Services;

public class TokenService : ITokenService {
    private readonly JwtOptions _options;

    public TokenService(JwtOptions options) {
        _options = options;
    }

    public string CreateToken(User user) {
        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.LoginName)
        };

        if (!string.IsNullOrEmpty(user.RoleName)) {
            claims.Add(new Claim(ClaimTypes.Role, user.RoleName));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateRefreshToken() {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}
