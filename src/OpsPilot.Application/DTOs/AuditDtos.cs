namespace OpsPilot.Application.DTOs;

public record AuditLogResponse(
  DateTime At,
  string Actor,
  string Action,
  string Entity,
  string EntityId
);
