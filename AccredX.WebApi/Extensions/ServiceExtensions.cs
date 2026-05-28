using System.Text;
using AccredX.WebApi.Auth;
using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AccredX.WebApi.Extensions;

public static class ServiceExtensions
{
    // ── Database ──────────────────────────────────────────────────────────

    /// <summary>
    /// Registers the EF Core DbContext.
    /// ● When <c>ConnectionStrings:DefaultConnection</c> is set → SQL Server (production).
    /// ● Otherwise → In-Memory database (development / simulation).
    /// Switching to SQL Server later requires only adding the connection string
    /// to appsettings.Production.json (and running EF migrations).
    /// </summary>
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(connStr))
        {
            // ── Production: SQL Server ────────────────────────────────────
            services.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlServer(connStr,
                    sql => sql.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null)));
        }
        else
        {
            // ── Development: In-Memory (simulates SQL Server) ─────────────
            services.AddDbContext<AppDbContext>(opts =>
                opts.UseInMemoryDatabase("AccredXDb"));
        }

        return services;
    }

    // ── JWT Authentication ────────────────────────────────────────────────

    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration config)
    {
        var key      = config["Jwt:Key"]      ?? throw new InvalidOperationException("Jwt:Key is missing.");
        var issuer   = config["Jwt:Issuer"]   ?? "AccredX.WebApi";
        var audience = config["Jwt:Audience"] ?? "AccredX.App";

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateIssuer           = true,
                    ValidIssuer              = issuer,
                    ValidateAudience         = true,
                    ValidAudience            = audience,
                    ValidateLifetime         = true,
                    ClockSkew                = TimeSpan.FromSeconds(30)
                };

                // Return JSON error envelopes instead of the default HTML challenge
                opts.Events = new JwtBearerEvents
                {
                    OnChallenge = ctx =>
                    {
                        ctx.HandleResponse();
                        ctx.Response.StatusCode  = 401;
                        ctx.Response.ContentType = "application/json";
                        return ctx.Response.WriteAsync(
                            """{"success":false,"error":{"code":"UNAUTHORIZED","message":"Authentication required."}}""");
                    },
                    OnForbidden = ctx =>
                    {
                        ctx.Response.StatusCode  = 403;
                        ctx.Response.ContentType = "application/json";
                        return ctx.Response.WriteAsync(
                            """{"success":false,"error":{"code":"FORBIDDEN","message":"You do not have permission to perform this action."}}""");
                    }
                };
            });

        services.AddAuthorization();
        return services;
    }

    // ── Swagger / OpenAPI ─────────────────────────────────────────────────

    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title       = "AccredX API",
                Version     = "v1",
                Description = """
                    AccredX accreditation management REST API.

                    **Quick start**
                    1. Call `POST /api/auth/login` with one of the demo accounts below.
                    2. Copy the `token` from the response.
                    3. Click **Authorize** → paste `Bearer <token>`.
                    4. All protected endpoints are now accessible.

                    **Demo accounts**

                    | Username | Password  | Role  |
                    |----------|-----------|-------|
                    | admin    | Admin@123 | Admin |
                    | jsmith   | User@123  | User  |
                    """,
                Contact = new OpenApiContact
                {
                    Name  = "AccredX Support",
                    Email = "support@accredx.com"
                }
            });

            // JWT Bearer security definition
            var jwtScheme = new OpenApiSecurityScheme
            {
                Name         = "Authorization",
                Type         = SecuritySchemeType.Http,
                Scheme       = "bearer",
                BearerFormat = "JWT",
                In           = ParameterLocation.Header,
                Description  = "Enter your JWT token (without the 'Bearer ' prefix)."
            };
            c.AddSecurityDefinition("Bearer", jwtScheme);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id   = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // Include XML doc comments (enable in csproj if desired)
            // var xml = Path.Combine(AppContext.BaseDirectory, "AccredX.WebApi.xml");
            // if (File.Exists(xml)) c.IncludeXmlComments(xml);
        });

        return services;
    }

    // ── CORS ──────────────────────────────────────────────────────────────

    public static IServiceCollection AddMobileCors(this IServiceCollection services)
    {
        services.AddCors(opts => opts.AddDefaultPolicy(p =>
            p.AllowAnyOrigin()
             .AllowAnyMethod()
             .AllowAnyHeader()));

        return services;
    }
}
