using OpsPilot.Domain.Common;
using OpsPilot.Domain.Enums;

namespace OpsPilot.Domain.Entities;

public sealed class AppUser : AuditableEntity
{
  public string Username { get; set; } = string.Empty;

  public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
  public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

  public UserRole Role { get; set; } = UserRole.Viewer;
  public bool IsActive { get; set; } = true;
}
