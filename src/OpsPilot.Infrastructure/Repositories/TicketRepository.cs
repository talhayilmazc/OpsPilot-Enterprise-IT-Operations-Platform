using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Contracts;
using OpsPilot.Domain.Entities;
using OpsPilot.Infrastructure.Persistence;

namespace OpsPilot.Infrastructure.Repositories;

public sealed class TicketRepository : ITicketRepository
{
  private readonly AppDbContext _db;

  public TicketRepository(AppDbContext db)
  {
    _db = db;
  }

  public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct)
    => _db.Tickets.FirstOrDefaultAsync(x => x.Id == id, ct);

  public Task<List<Ticket>> GetLatestAsync(int take, CancellationToken ct)
    => _db.Tickets.AsNoTracking()
      .OrderByDescending(x => x.CreatedAtUtc)
      .Take(Math.Clamp(take, 1, 200))
      .ToListAsync(ct);

  public Task AddAsync(Ticket ticket, CancellationToken ct)
    => _db.Tickets.AddAsync(ticket, ct).AsTask();

  public Task SaveChangesAsync(CancellationToken ct)
    => _db.SaveChangesAsync(ct);
}
