using Microsoft.EntityFrameworkCore;
using OpsPilot.Domain.Entities;

namespace OpsPilot.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<AppUser> Users => Set<AppUser>();
  public DbSet<Ticket> Tickets => Set<Ticket>();
  public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

  protected override void OnModelCreating(ModelBuilder b)
  {
    b.Entity<AppUser>(e =>
    {
      e.HasKey(x => x.Id);
      e.Property(x => x.Username).IsRequired().HasMaxLength(64);
      e.HasIndex(x => x.Username).IsUnique();
      e.Property(x => x.PasswordHash).IsRequired();
      e.Property(x => x.PasswordSalt).IsRequired();
      e.Property(x => x.IsActive).IsRequired();
      e.Property(x => x.Role).IsRequired();
    });

    b.Entity<Ticket>(e =>
    {
      e.HasKey(x => x.Id);
      e.Property(x => x.Title).IsRequired().HasMaxLength(160);
      e.Property(x => x.Description).IsRequired().HasMaxLength(4000);
      e.Property(x => x.Priority).IsRequired();
      e.Property(x => x.Status).IsRequired();
      e.Property(x => x.CreatedByUserId).IsRequired();
    });

    b.Entity<AuditLog>(e =>
    {
      e.HasKey(x => x.Id);
      e.Property(x => x.Action).IsRequired().HasMaxLength(120);
      e.Property(x => x.Entity).IsRequired().HasMaxLength(80);
      e.Property(x => x.EntityId).IsRequired().HasMaxLength(80);
      e.Property(x => x.Data).IsRequired();
    });
  }
}
