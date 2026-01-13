using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Contracts;
using OpsPilot.Domain.Entities;
using OpsPilot.Infrastructure.Persistence;

namespace OpsPilot.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
  private readonly AppDbContext _db;

  public UserRepository(AppDbContext db)
  {
    _db = db;
  }

  public Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct)
  {
    var u = username.Trim().ToLowerInvariant();
    return _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == u, ct);
  }

  public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct)
  {
    return _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
  }
}
