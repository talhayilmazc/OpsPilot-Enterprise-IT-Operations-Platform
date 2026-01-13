using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpsPilot.Application.Contracts;
using OpsPilot.Application.DTOs;
using OpsPilot.Application.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace OpsPilot.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
  private readonly AuthService _auth;
  private readonly IUserRepository _users;
  private readonly IJwtTokenService _jwt;
  private readonly IRefreshTokenService _refresh;

  public AuthController(AuthService auth, IUserRepository users, IJwtTokenService jwt, IRefreshTokenService refresh)
  {
    _auth = auth;
    _users = users;
    _jwt = jwt;
    _refresh = refresh;
  }

  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
  {
    var res = await _auth.LoginAsync(req, ct);
    if (res is null) return Unauthorized(new { error = "invalid_credentials" });
    return Ok(res);
  }

  [HttpPost("refresh")]
  [AllowAnonymous]
  public async Task<IActionResult> Refresh([FromBody] dynamic body, CancellationToken ct)
  {
    string accessToken = body?.accessToken;
    string refreshToken = body?.refreshToken;

    if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
      return BadRequest(new { error = "missing_tokens" });

    var handler = new JwtSecurityTokenHandler();
    var jwt = handler.ReadJwtToken(accessToken);

    var sub = jwt.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub)?.Value;
    var username = jwt.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.UniqueName)?.Value;
    var role = jwt.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;

    if (!Guid.TryParse(sub, out var userId) || username is null || role is null)
      return Unauthorized(new { error = "invalid_access_token" });

    var ok = await _refresh.ValidateAsync(userId, refreshToken, ct);
    if (!ok) return Unauthorized(new { error = "invalid_refresh" });

    // rotate refresh token
    await _refresh.RevokeAsync(userId, refreshToken, ct);
    var newRefresh = await _refresh.CreateAsync(userId, ct);
    var newAccess = _jwt.CreateAccessToken(userId, username, role);

    return Ok(new TokenResponse(newAccess, newRefresh));
  }
}
