using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpsPilot.Application.DTOs;
using OpsPilot.Application.Services;
using System.IdentityModel.Tokens.Jwt;

namespace OpsPilot.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public sealed class TicketsController : ControllerBase
{
  private readonly TicketService _tickets;

  public TicketsController(TicketService tickets)
  {
    _tickets = tickets;
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateTicketRequest req, CancellationToken ct)
  {
    var sub = User.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub)?.Value;
    if (!Guid.TryParse(sub, out var userId))
      return Unauthorized();

    var username = User.Identity?.Name ?? "unknown";

    var res = await _tickets.CreateAsync(req, userId, username, ct);
    return Ok(res);
  }

  [HttpGet("latest")]
  public async Task<IActionResult> Latest([FromQuery] int take = 20, CancellationToken ct = default)
  {
    var res = await _tickets.LatestAsync(take, ct);
    return Ok(res);
  }
}
