using FluentAssertions;
using OpsPilot.Application.DTOs;
using OpsPilot.Domain.Enums;
using OpsPilot.Tests.Integration.Fixtures;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace OpsPilot.Tests.Integration;

public sealed class AuthAndTicketsTests : IClassFixture<TestAppFactory>
{
  private readonly TestAppFactory _factory;

  public AuthAndTicketsTests(TestAppFactory factory)
  {
    _factory = factory;
  }

  [Fact]
  public async Task Login_ShouldReturnTokens_ThenCreateTicket_ShouldSucceed()
  {
    var client = _factory.CreateClient();

    // 1) login (seeded admin)
    var login = new LoginRequest("admin", "admin123!");
    var loginRes = await client.PostAsJsonAsync("/api/auth/login", login);

    loginRes.StatusCode.Should().Be(HttpStatusCode.OK);

    var tokens = await loginRes.Content.ReadFromJsonAsync<TokenResponse>();
    tokens.Should().NotBeNull();
    tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();
    tokens.RefreshToken.Should().NotBeNullOrWhiteSpace();

    client.DefaultRequestHeaders.Authorization =
      new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.AccessToken);

    // 2) create ticket
    var create = new CreateTicketRequest(
      Title: "Prod incident: API latency spike",
      Description: "Latency increased after deployment. Need quick RCA & mitigation.",
      Priority: TicketPriority.High
    );

    var createRes = await client.PostAsJsonAsync("/api/tickets", create);
    createRes.StatusCode.Should().Be(HttpStatusCode.OK);

    var ticket = await createRes.Content.ReadFromJsonAsync<TicketResponse>();
    ticket.Should().NotBeNull();
    ticket!.Title.Should().Contain("Prod incident");
    ticket.Priority.Should().Be(TicketPriority.High);

    // 3) latest tickets
    var latestRes = await client.GetAsync("/api/tickets/latest?take=5");
    latestRes.StatusCode.Should().Be(HttpStatusCode.OK);

    var latest = await latestRes.Content.ReadFromJsonAsync<List<TicketResponse>>();
    latest.Should().NotBeNull();
    latest!.Count.Should().BeGreaterThan(0);
  }

  [Fact]
  public async Task Login_WithWrongPassword_ShouldReturn401()
  {
    var client = _factory.CreateClient();

    var login = new LoginRequest("admin", "WRONG!");
    var res = await client.PostAsJsonAsync("/api/auth/login", login);

    res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
  }
}
