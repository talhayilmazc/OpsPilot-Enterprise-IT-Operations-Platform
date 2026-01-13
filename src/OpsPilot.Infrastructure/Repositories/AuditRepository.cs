using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Contracts;
using OpsPilot.Domain.Entities;
using OpsPilot.Infrastructure.Persistence;

namespace OpsPilot.Infrastructure.Repositories;

public sealed class AuditRepository : IAuditRepository
{
  private readonly AppDbContext _db;

  public AuditRepository(AppDbContext db)
  {
    _db = db;
  }

  public Task AddAsync(AuditLog log, CancellationToken ct)
    => _db.AuditLogs.AddAsync(log, ct).AsTask();

  public Task<List<AuditLog>> GetLatestAsync(int take, CancellationToken ct)
    => _db.AuditLogs.AsNoTracking()
      .OrderByDescending(x => x.CreatedAtUtc)
      .Take(Math.Clamp(take, 1, 500))
      .ToListAsync(ct);

  public Task SaveChangesAsync(CancellationToken ct)
    => _db.SaveChangesAsync(ct);
}
