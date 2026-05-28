using AccredX.WebApi.Common;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser>          Users        => Set<AppUser>();
    public DbSet<AccredApplication> Applications => Set<AccredApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── AppUser ───────────────────────────────────────────────────────
        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(64).IsRequired();
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
            e.Property(u => u.PasswordHash).IsRequired();
            e.Property(u => u.Role).HasMaxLength(32).IsRequired();
            e.Ignore(u => u.FullName);
        });

        // ── AccredApplication ─────────────────────────────────────────────
        modelBuilder.Entity<AccredApplication>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasOne(a => a.User)
             .WithMany()
             .HasForeignKey(a => a.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.Property(a => a.FirstName).HasMaxLength(128).IsRequired();
            e.Property(a => a.LastName).HasMaxLength(128).IsRequired();
        });

        // ── Seed data ─────────────────────────────────────────────────────
        DataSeeder.Seed(modelBuilder);
    }
}
