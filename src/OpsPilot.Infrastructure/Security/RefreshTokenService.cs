using OpsPilot.Application.Contracts;
using StackExchange.Redis;
using System.Security.Cryptography;

namespace OpsPilot.Infrastructure.Security;

public sealed class RefreshTokenService : IRefreshTokenService
{
  private readonly IConnectionMultiplexer _redis;

  public RefreshTokenService(IConnectionMultiplexer redis)
  {
    _redis = redis;
  }

  private static string Key(Guid userId) => $"refresh:{userId:N}";

  public async Task<string> CreateAsync(Guid userId, CancellationToken ct)
  {
    var tokenBytes = RandomNumberGenerator.GetBytes(32);
    var token = Convert.ToBase64String(tokenBytes);

    var db = _redis.GetDatabase();
    // Store only latest refresh token (simple rotation model)
    await db.StringSetAsync(Key(userId), token, expiry: TimeSpan.FromDays(7));

    return token;
  }

  public async Task<bool> ValidateAsync(Guid userId, string token, CancellationToken ct)
  {
    var db = _redis.GetDatabase();
    var stored = await db.StringGetAsync(Key(userId));
    if (stored.IsNullOrEmpty) return false;
    return stored.ToString() == token;
  }

  public async Task RevokeAsync(Guid userId, string token, CancellationToken ct)
  {
    var db = _redis.GetDatabase();
    var stored = await db.StringGetAsync(Key(userId));
    if (!stored.IsNullOrEmpty && stored.ToString() == token)
    {
      await db.KeyDeleteAsync(Key(userId));
    }
  }
}
