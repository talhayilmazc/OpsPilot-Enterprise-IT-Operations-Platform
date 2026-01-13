using Microsoft.EntityFrameworkCore;
using OpsPilot.Application.Contracts;
using OpsPilot.Domain.Entities;
using OpsPilot.Domain.Enums;
using OpsPilot.Infrastructure.Persistence;

namespace OpsPilot.Api.Extensions;

public static class ServiceCollectionExtensions
{
  public static async Task ApplyMigrationsAndSeedAdmin(this WebApplication app)
  {
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    // Seed admin user (idempotent)
    var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    var username = (cfg["AdminSeed:Username"] ?? "admin").Trim().ToLowerInvariant();
    var password = cfg["AdminSeed:Password"] ?? "admin123!";
    var roleRaw  = cfg["AdminSeed:Role"] ?? "Admin";

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    if (await db.Users.AnyAsync(u => u.Username == username))
      return;

    var (hash, salt) = hasher.HashPassword(password);

    var role = Enum.TryParse<UserRole>(roleRaw, true, out var parsed)
      ? parsed
      : UserRole.Admin;

    db.Users.Add(new AppUser
    {
      Username = username,
      PasswordHash = hash,
      PasswordSalt = salt,
      Role = role,
      IsActive = true,
      CreatedAtUtc = DateTime.UtcNow,
      CreatedBy = "seed"
    });

    await db.SaveChangesAsync();
  }
}
