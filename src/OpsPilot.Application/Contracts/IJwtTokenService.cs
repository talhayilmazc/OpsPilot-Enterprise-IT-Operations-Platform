namespace OpsPilot.Application.Contracts;

public interface IJwtTokenService
{
  string CreateAccessToken(Guid userId, string username, string role);
}
