using OpsPilot.Domain.Common;

namespace OpsPilot.Domain.Entities;

public sealed class RefreshToken : AuditableEntity
{
  public Guid UserId { get; set; }
  public string Token { get; set; } = string.Empty;
  public DateTime ExpiresAtUtc { get; set; }
  public bool Revoked { get; set; }
}
