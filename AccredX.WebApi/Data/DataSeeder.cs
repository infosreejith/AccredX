using AccredX.WebApi.Common;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Data;

/// <summary>
/// Provides deterministic seed data for the in-memory (and future SQL Server) database.
/// Passwords are PBKDF2-hashed at seed time.
/// </summary>
public static class DataSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // ── Users ─────────────────────────────────────────────────────────
        // Admin:  admin / Admin@123
        // User:   user  / User@123
        // User2:  jdoe  / User@123
        var users = new[]
        {
            new AppUser
            {
                Id           = 1,
                Username     = "admin",
                Email        = "admin@accredx.com",
                PasswordHash = PasswordHelper.Hash("Admin@123"),
                FirstName    = "System",
                LastName     = "Administrator",
                Role         = UserRoles.Admin,
                IsActive     = true,
                CreatedAt    = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id           = 2,
                Username     = "jsmith",
                Email        = "john.smith@accredx.com",
                PasswordHash = PasswordHelper.Hash("User@123"),
                FirstName    = "John",
                LastName     = "Smith",
                Role         = UserRoles.User,
                IsActive     = true,
                CreatedAt    = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id           = 3,
                Username     = "adavis",
                Email        = "alice.davis@bbc.com",
                PasswordHash = PasswordHelper.Hash("User@123"),
                FirstName    = "Alice",
                LastName     = "Davis",
                Role         = UserRoles.User,
                IsActive     = true,
                CreatedAt    = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id           = 4,
                Username     = "mkarim",
                Email        = "m.karim@aljazeera.net",
                PasswordHash = PasswordHelper.Hash("User@123"),
                FirstName    = "Mohammed",
                LastName     = "Karim",
                Role         = UserRoles.User,
                IsActive     = true,
                CreatedAt    = new DateTime(2026, 1, 12, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id           = 5,
                Username     = "lchen",
                Email        = "l.chen@reuters.com",
                PasswordHash = PasswordHelper.Hash("User@123"),
                FirstName    = "Li",
                LastName     = "Chen",
                Role         = UserRoles.User,
                IsActive     = true,
                CreatedAt    = new DateTime(2026, 1, 14, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        // ── Applications ──────────────────────────────────────────────────
        var apps = new[]
        {
            new AccredApplication
            {
                Id           = 1,
                UserId       = 2,
                FirstName    = "John",
                LastName     = "Smith",
                Organisation = "Reuters",
                Category     = "Press",
                Profession   = "Journalist",
                Nationality  = "British",
                PassportNo   = "GB12345678",
                AccessZones  = "1,2,5",
                Status       = ApplicationStatus.Approved,
                CreatedAt    = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc),
                SubmittedAt  = new DateTime(2026, 2, 2, 10, 0, 0, DateTimeKind.Utc),
                ReviewedAt   = new DateTime(2026, 2, 5, 14, 0, 0, DateTimeKind.Utc),
                ReviewedBy   = "admin"
            },
            new AccredApplication
            {
                Id           = 2,
                UserId       = 3,
                FirstName    = "Alice",
                LastName     = "Davis",
                Organisation = "BBC",
                Category     = "Broadcast",
                Profession   = "Reporter",
                Nationality  = "British",
                PassportNo   = "GB98765432",
                AccessZones  = "1,2,3,4",
                Status       = ApplicationStatus.Submitted,
                CreatedAt    = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc),
                SubmittedAt  = new DateTime(2026, 3, 11, 11, 0, 0, DateTimeKind.Utc)
            },
            new AccredApplication
            {
                Id           = 3,
                UserId       = 4,
                FirstName    = "Mohammed",
                LastName     = "Karim",
                Organisation = "Al Jazeera",
                Category     = "Broadcast",
                Profession   = "Cameraman",
                Nationality  = "Qatari",
                PassportNo   = "QA54321098",
                AccessZones  = "1,2",
                Status       = ApplicationStatus.UnderReview,
                CreatedAt    = new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc),
                SubmittedAt  = new DateTime(2026, 4, 2, 9, 0, 0, DateTimeKind.Utc)
            },
            new AccredApplication
            {
                Id           = 4,
                UserId       = 5,
                FirstName    = "Li",
                LastName     = "Chen",
                Organisation = "Reuters",
                Category     = "Press",
                Profession   = "Photographer",
                Nationality  = "Chinese",
                PassportNo   = "CN11223344",
                AccessZones  = "1,2,5,Bibs",
                Status       = ApplicationStatus.Approved,
                CreatedAt    = new DateTime(2026, 4, 15, 10, 0, 0, DateTimeKind.Utc),
                SubmittedAt  = new DateTime(2026, 4, 16, 11, 0, 0, DateTimeKind.Utc),
                ReviewedAt   = new DateTime(2026, 4, 18, 16, 0, 0, DateTimeKind.Utc),
                ReviewedBy   = "admin"
            },
            new AccredApplication
            {
                Id           = 5,
                UserId       = 2,
                FirstName    = "John",
                LastName     = "Smith",
                Organisation = "Reuters",
                Category     = "Press",
                Profession   = "Journalist",
                Nationality  = "British",
                PassportNo   = "GB12345678",
                AccessZones  = "1,2",
                Status       = ApplicationStatus.Draft,
                CreatedAt    = new DateTime(2026, 5, 1, 9, 0, 0, DateTimeKind.Utc)
            },
            new AccredApplication
            {
                Id           = 6,
                UserId       = 3,
                FirstName    = "Alice",
                LastName     = "Davis",
                Organisation = "BBC",
                Category     = "Broadcast",
                Profession   = "Reporter",
                Nationality  = "British",
                PassportNo   = "GB98765432",
                AccessZones  = "1,2,3",
                Status       = ApplicationStatus.Rejected,
                Remarks      = "Incomplete documentation submitted.",
                CreatedAt    = new DateTime(2026, 3, 20, 9, 0, 0, DateTimeKind.Utc),
                SubmittedAt  = new DateTime(2026, 3, 21, 10, 0, 0, DateTimeKind.Utc),
                ReviewedAt   = new DateTime(2026, 3, 25, 14, 0, 0, DateTimeKind.Utc),
                ReviewedBy   = "admin"
            }
        };

        modelBuilder.Entity<AppUser>().HasData(users);
        modelBuilder.Entity<AccredApplication>().HasData(apps);
    }
}
