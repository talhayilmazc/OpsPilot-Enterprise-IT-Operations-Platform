using OpsPilot.Domain.Common;

namespace OpsPilot.Domain.Entities;

public sealed class AuditLog : AuditableEntity
{
  public Guid? UserId { get; set; }
  public string Action { get; set; } = string.Empty;
  public string Entity { get; set; } = string.Empty;
  public string EntityId { get; set; } = string.Empty;
  public string Data { get; set; } = "{}";
}
