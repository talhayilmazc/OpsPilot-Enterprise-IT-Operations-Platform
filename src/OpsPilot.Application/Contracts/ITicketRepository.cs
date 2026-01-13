using OpsPilot.Domain.Entities;

namespace OpsPilot.Application.Contracts;

public interface ITicketRepository
{
  Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct);
  Task<List<Ticket>> GetLatestAsync(int take, CancellationToken ct);
  Task AddAsync(Ticket ticket, CancellationToken ct);
  Task SaveChangesAsync(CancellationToken ct);
}
