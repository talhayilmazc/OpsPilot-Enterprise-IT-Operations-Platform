using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Contracts;

public interface IUserRepository
{
  Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct);
  Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct);
}
