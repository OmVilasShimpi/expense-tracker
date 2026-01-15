using BCrypt.Net;
using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Filters;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/register", async (RegisterDto dto, AppDbContext db, IConfiguration cfg) =>
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            if (await db.Users.AnyAsync(u => u.Email == email))
                throw new ConflictException("Email already registered.");

            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();

            var (token, expires) = EndpointHelpers.CreateJwt(user, cfg);
            return Results.Created($"/users/{user.Id}", new AuthResponseDto(token, expires));
        })
        .AddEndpointFilter(new ValidateFilter<RegisterDto>())
        .WithSummary("Register a new user and receive a JWT")
        .RequireRateLimiting("auth");

        app.MapPost("/auth/login", async (LoginDto dto, AppDbContext db, IConfiguration cfg) =>
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
                throw new UnauthorizedException("Invalid email or password.");

            var ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok)
                throw new UnauthorizedException("Invalid email or password.");

            var (token, expires) = EndpointHelpers.CreateJwt(user, cfg);
            return Results.Ok(new AuthResponseDto(token, expires));
        })
        .AddEndpointFilter(new ValidateFilter<LoginDto>())
        .WithSummary("Login and receive a JWT")
        .RequireRateLimiting("auth");
    }
}
