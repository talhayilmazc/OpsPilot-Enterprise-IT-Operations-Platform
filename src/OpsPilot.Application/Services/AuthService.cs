using OpsPilot.Application.Contracts;
using OpsPilot.Application.DTOs;

namespace OpsPilot.Application.Services;

public sealed class AuthService
{
  private readonly IUserRepository _users;
  private readonly IPasswordHasher _hasher;
  private readonly IJwtTokenService _jwt;
  private readonly IRefreshTokenService _refresh;

  public AuthService(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtTokenService jwt,
    IRefreshTokenService refresh)
  {
    _users = users;
    _hasher = hasher;
    _jwt = jwt;
    _refresh = refresh;
  }

  public async Task<TokenResponse?> LoginAsync(LoginRequest req, CancellationToken ct)
  {
    var user = await _users.GetByUsernameAsync(req.Username.ToLowerInvariant(), ct);
    if (user is null || !user.IsActive)
      return null;

    if (!_hasher.Verify(req.Password, user.PasswordHash, user.PasswordSalt))
      return null;

    var access = _jwt.CreateAccessToken(user.Id, user.Username, user.Role.ToString());
    var refresh = await _refresh.CreateAsync(user.Id, ct);

    return new TokenResponse(access, refresh);
  }
}
