using AccredX.WebApi.Auth;
using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using AccredX.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────

builder.Services
    .AddDatabase(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddSwaggerWithJwt()
    .AddMobileCors();

builder.Services.AddControllers();
builder.Services.AddTransient<IJwtService, JwtService>();
builder.Services.AddTransient<GlobalExceptionHandler>();

// ── Build ─────────────────────────────────────────────────────────────────────

var app = builder.Build();

// ── Seed in-memory database on startup ───────────────────────────────────────

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // For in-memory: EnsureCreated() applies OnModelCreating (including seed data).
    // For SQL Server: use db.Database.Migrate() instead.
    if (db.Database.IsInMemory())
    {
        db.Database.EnsureCreated();
        app.Logger.LogInformation("In-memory database initialised and seeded.");
    }
    else
    {
        // SQL Server path — run pending migrations automatically on startup.
        // For production you may prefer to run migrations as a separate deployment step.
        db.Database.Migrate();
        app.Logger.LogInformation("SQL Server migrations applied.");
    }
}

// ── Pipeline ──────────────────────────────────────────────────────────────────

app.UseMiddleware<GlobalExceptionHandler>();

app.UseCors();

// Swagger in all environments (lock down in production behind auth/IP if needed)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AccredX API v1");
    c.RoutePrefix        = "swagger";
    c.DocumentTitle      = "AccredX API";
    c.DisplayRequestDuration();
    c.EnableDeepLinking();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Redirect root → Swagger for convenience
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Logger.LogInformation(
    "AccredX API running at {Urls}", string.Join(", ", builder.WebHost.GetSetting("urls") ?? "http://localhost:5000"));

app.Run();
