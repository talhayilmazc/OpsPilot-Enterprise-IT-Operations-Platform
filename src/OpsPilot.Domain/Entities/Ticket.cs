using OpsPilot.Domain.Common;
using OpsPilot.Domain.Enums;

namespace OpsPilot.Domain.Entities;

public sealed class Ticket : AuditableEntity
{
  public string Title { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;

  public TicketPriority Priority { get; set; } = TicketPriority.Medium;
  public TicketStatus Status { get; set; } = TicketStatus.Open;

  public DateTime? DueAtUtc { get; set; }

  public Guid CreatedByUserId { get; set; }
}
