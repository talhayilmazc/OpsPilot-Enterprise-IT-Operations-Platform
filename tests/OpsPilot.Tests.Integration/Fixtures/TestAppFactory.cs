using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace OpsPilot.Tests.Integration.Fixtures;

public sealed class TestAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
  private readonly PostgreSqlContainer _pg = new PostgreSqlBuilder()
    .WithImage("postgres:16")
    .WithDatabase("opspilot_test")
    .WithUsername("opspilot")
    .WithPassword("opspilot")
    .Build();

  private readonly RedisContainer _redis = new RedisBuilder()
    .WithImage("redis:7")
    .Build();

  public string PgConnectionString => _pg.GetConnectionString();
  public string RedisConnectionString => $"{_redis.Hostname}:{_redis.GetMappedPublicPort(6379)}";

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Testing");

    builder.ConfigureAppConfiguration((ctx, cfg) =>
    {
      var overrides = new Dictionary<string, string?>
      {
        ["ConnectionStrings:Default"] = PgConnectionString,
        ["Redis:Connection"] = RedisConnectionString,

        // JWT values (test safe)
        ["Jwt:Issuer"] = "OpsPilot",
        ["Jwt:Audience"] = "OpsPilot",
        ["Jwt:Key"] = "THIS_IS_A_TEST_KEY_CHANGE_ME_TO_32_CHARS_MIN!",

        // seed admin for tests
        ["AdminSeed:Username"] = "admin",
        ["AdminSeed:Password"] = "admin123!",
        ["AdminSeed:Role"] = "Admin"
      };

      cfg.AddInMemoryCollection(overrides);
    });
  }

  public async Task InitializeAsync()
  {
    await _pg.StartAsync();
    await _redis.StartAsync();
  }

  public new async Task DisposeAsync()
  {
    await _redis.DisposeAsync();
    await _pg.DisposeAsync();
  }
}
