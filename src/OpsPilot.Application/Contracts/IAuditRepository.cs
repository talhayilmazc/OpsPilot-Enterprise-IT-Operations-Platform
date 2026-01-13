using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Contracts;

public interface IAuditRepository
{
  Task AddAsync(AuditLog log, CancellationToken ct);
  Task<List<AuditLog>> GetLatestAsync(int take, CancellationToken ct);
  Task SaveChangesAsync(CancellationToken ct);
}
