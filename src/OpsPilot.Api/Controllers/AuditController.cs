using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpsPilot.Application.Contracts;

namespace OpsPilot.Api.Controllers;

[ApiController]
[Route("api/audit")]
[Authorize(Roles = "Admin")]
public sealed class AuditController : ControllerBase
{
  private readonly IAuditRepository _audit;

  public AuditController(IAuditRepository audit)
  {
    _audit = audit;
  }

  [HttpGet("latest")]
  public async Task<IActionResult> Latest([FromQuery] int take = 50, CancellationToken ct = default)
  {
    var logs = await _audit.GetLatestAsync(take, ct);

    var res = logs.Select(x => new
    {
      at = x.CreatedAtUtc,
      userId = x.UserId,
      action = x.Action,
      entity = x.Entity,
      entityId = x.EntityId
    });

    return Ok(res);
  }
}
