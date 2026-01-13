using OpsPilot.Domain.Enums;

namespace OpsPilot.Application.DTOs;

public record CreateTicketRequest(string Title, string Description, TicketPriority Priority);

public record TicketResponse(
  Guid Id,
  string Title,
  string Description,
  TicketPriority Priority,
  TicketStatus Status,
  DateTime CreatedAtUtc
);
