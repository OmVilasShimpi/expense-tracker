using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Api.Endpoints;

public static class EndpointHelpers
{
    public static IResult ToProblem(HttpContext httpContext, int statusCode, string title, string? detail = null, object? errors = null)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var body = new
        {
            type = $"https://httpstatuses.com/{statusCode}",
            title,
            status = statusCode,
            detail,
            traceId,
            errors
        };

        return Results.Json(body, statusCode: statusCode, contentType: "application/problem+json");
    }

    public static (string token, DateTime expiresAt) CreateJwt(User user, IConfiguration cfg)
    {
        var jwt = cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpiryMinutes"));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public static int GetUserId(ClaimsPrincipal userClaims)
    {
        var raw = userClaims.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var userId))
            throw new UnauthorizedException("Invalid token.");

        return userId;
    }
}
