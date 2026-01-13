namespace OpsPilot.Application.Contracts;

public interface IRefreshTokenService
{
  Task<string> CreateAsync(Guid userId, CancellationToken ct);
  Task<bool> ValidateAsync(Guid userId, string token, CancellationToken ct);
  Task RevokeAsync(Guid userId, string token, CancellationToken ct);
}
