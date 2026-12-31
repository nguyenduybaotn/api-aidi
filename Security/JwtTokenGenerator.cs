using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API_AIDI.Models;
using Microsoft.IdentityModel.Tokens;

namespace API_AIDI.Security;

/// <summary>
/// Triển khai sinh JWT Bearer Token theo tiêu chuẩn RFC 7519.
/// </summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    /// <inheritdoc />
    public (string Token, DateTime ExpiresAtUtc) GenerateToken(TaiKhoanApi user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var keyString = _configuration["Jwt:Key"] ?? "AIDI_DEFAULT_SUPER_SECRET_KEY_FOR_LOCAL_DEVELOPMENT_2026!";
        var issuer = _configuration["Jwt:Issuer"] ?? "AIDI_API";
        var audience = _configuration["Jwt:Audience"] ?? "AIDI_Clients";
        var durationMinutes = _configuration.GetValue<int>("Jwt:DurationInMinutes", 1440); // Mặc định 24h

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(durationMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.TenDangNhap),
            new(ClaimTypes.GivenName, user.HoTen),
            new(ClaimTypes.Role, user.VaiTro),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return (tokenHandler.WriteToken(token), expiresAt);
    }
}

