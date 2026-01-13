using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpsPilot.Api.Extensions;
using OpsPilot.Api.Middleware;
using OpsPilot.Application.Contracts;
using OpsPilot.Application.Services;
using OpsPilot.Infrastructure.Clock;
using OpsPilot.Infrastructure.Jobs;
using OpsPilot.Infrastructure.Persistence;
using OpsPilot.Infrastructure.Repositories;
using OpsPilot.Infrastructure.Security;
using Serilog;
using StackExchange.Redis;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Logging (structured)
Log.Logger = new LoggerConfiguration()
  .ReadFrom.Configuration(builder.Configuration)
  .Enrich.FromLogContext()
  .WriteTo.Console()
  .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Db
builder.Services.AddDbContext<AppDbContext>(opt =>
  opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
  ConnectionMultiplexer.Connect(builder.Configuration["Redis:Connection"] ?? "localhost:6379"));

// DI (App + Infra)
builder.Services.AddScoped<IClock, SystemClock>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<IAuditRepository, AuditRepository>();

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<AuditService>();

// Auth (JWT)
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "OpsPilot";
var audience = builder.Configuration["Jwt:Audience"] ?? "OpsPilot";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(o =>
  {
    o.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateIssuerSigningKey = true,
      ValidateLifetime = true,
      ValidIssuer = issuer,
      ValidAudience = audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
      ClockSkew = TimeSpan.FromSeconds(30)
    };
  });

builder.Services.AddAuthorization();

// Rate limiting
builder.Services.AddRateLimiter(opt =>
{
  opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

  opt.AddPolicy("default", ctx =>
    RateLimitPartition.GetFixedWindowLimiter(
      partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "anon",
      factory: _ => new FixedWindowRateLimiterOptions
      {
        PermitLimit = 100,
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0
      }));
});

// Health
builder.Services.AddHealthChecks()
  .AddNpgSql(builder.Configuration.GetConnectionString("Default")!)
  .AddRedis(builder.Configuration["Redis:Connection"] ?? "localhost:6379");

// Hangfire (background jobs)
builder.Services.AddHangfire(cfg =>
  cfg.UsePostgreSqlStorage(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHangfireServer();
builder.Services.AddTransient<SlaEscalationJob>();

var app = builder.Build();

// DB migrate + seed admin (demo-friendly)
await app.ApplyMigrationsAndSeedAdmin();

// Pipeline order matters
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging();
app.UseRateLimiter();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapHangfireDashboard("/hangfire");
app.MapControllers();

// Schedule recurring SLA check
RecurringJob.AddOrUpdate<SlaEscalationJob>(
  "sla-escalation",
  job => job.RunAsync(),
  Cron.Minutely);

app.Run();

public partial class Program { }
