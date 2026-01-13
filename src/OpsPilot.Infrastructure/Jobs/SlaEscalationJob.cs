using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Contracts;
using OpsPilot.Domain.Entities;
using OpsPilot.Domain.Enums;
using OpsPilot.Infrastructure.Persistence;

namespace OpsPilot.Infrastructure.Jobs;

public sealed class SlaEscalationJob
{
  private readonly AppDbContext _db;
  private readonly IClock _clock;

  public SlaEscalationJob(AppDbContext db, IClock clock)
  {
    _db = db;
    _clock = clock;
  }

  public async Task RunAsync()
  {
    var now = _clock.UtcNow;

    var overdue = await _db.Tickets
      .Where(t => t.Status == TicketStatus.Open && t.DueAtUtc != null && t.DueAtUtc < now)
      .ToListAsync();

    if (overdue.Count == 0) return;

    foreach (var t in overdue)
    {
      t.Priority = TicketPriority.Critical;
      t.UpdatedAtUtc = now;
      t.UpdatedBy = "job:sla";
      _db.AuditLogs.Add(new AuditLog
      {
        CreatedAtUtc = now,
        CreatedBy = "job:sla",
        Action = "Ticket.SlaEscalated",
        Entity = "Ticket",
        EntityId = t.Id.ToString()
      });
    }

    await _db.SaveChangesAsync();
  }
}
