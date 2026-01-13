using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OpsPilot.Application.Contracts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OpsPilot.Infrastructure.Security;

public sealed class JwtTokenService : IJwtTokenService
{
  private readonly IConfiguration _cfg;

  public JwtTokenService(IConfiguration cfg)
  {
    _cfg = cfg;
  }

  public string CreateAccessToken(Guid userId, string username, string role)
  {
    var issuer = _cfg["Jwt:Issuer"] ?? "OpsPilot";
    var audience = _cfg["Jwt:Audience"] ?? "OpsPilot";
    var key = _cfg["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");

    var creds = new SigningCredentials(
      new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
      SecurityAlgorithms.HmacSha256);

    var claims = new List<Claim>
    {
      new(JwtRegisteredClaimNames.Sub, userId.ToString()),
      new(JwtRegisteredClaimNames.UniqueName, username),
      new(ClaimTypes.Role, role)
    };

    var token = new JwtSecurityToken(
      issuer: issuer,
      audience: audience,
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(15),
      signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
