using OpsPilot.Application.Contracts;
using OpsPilot.Application.DTOs;

namespace OpsPilot.Application.Services;

public sealed class AuditService
{
  private readonly IAuditRepository _audit;

  public AuditService(IAuditRepository audit)
  {
    _audit = audit;
  }
}
