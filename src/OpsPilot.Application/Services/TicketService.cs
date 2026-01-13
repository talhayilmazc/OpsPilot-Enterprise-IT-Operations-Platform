using OpsPilot.Application.Contracts;
using OpsPilot.Application.DTOs;
using OpsPilot.Domain.Entities;
using OpsPilot.Domain.Enums;

namespace OpsPilot.Application.Services;

public sealed class TicketService
{
  private readonly ITicketRepository _tickets;
  private readonly IAuditRepository _audit;
  private readonly IClock _clock;

  public TicketService(ITicketRepository tickets, IAuditRepository audit, IClock clock)
  {
    _tickets = tickets;
    _audit = audit;
    _clock = clock;
  }

  public async Task<TicketResponse> CreateAsync(
    CreateTicketRequest req,
    Guid actorId,
    string actorName,
    CancellationToken ct)
  {
    var ticket = new Ticket
    {
      Title = req.Title.Trim(),
      Description = req.Description.Trim(),
      Priority = req.Priority,
      Status = TicketStatus.Open,
      CreatedAtUtc = _clock.UtcNow,
      CreatedByUserId = actorId
    };

    await _tickets.AddAsync(ticket, ct);

    await _audit.AddAsync(new AuditLog
    {
      CreatedAtUtc = _clock.UtcNow,
      UserId = actorId,
      Action = "Ticket.Created",
      Entity = "Ticket",
      EntityId = ticket.Id.ToString()
    }, ct);

    await _tickets.SaveChangesAsync(ct);
    await _audit.SaveChangesAsync(ct);

    return new TicketResponse(
      ticket.Id,
      ticket.Title,
      ticket.Description,
      ticket.Priority,
      ticket.Status,
      ticket.CreatedAtUtc
    );
  }

  public async Task<List<TicketResponse>> LatestAsync(int take, CancellationToken ct)
  {
    var list = await _tickets.GetLatestAsync(take, ct);

    return list.Select(t =>
      new TicketResponse(t.Id, t.Title, t.Description, t.Priority, t.Status, t.CreatedAtUtc)
    ).ToList();
  }
}
