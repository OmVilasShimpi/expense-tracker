using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Endpoints;

public static class UtilityEndpoints
{
    public static void MapUtilityEndpoints(this WebApplication app)
    {
        app.MapGet("/db-check", async (AppDbContext db) =>
        {
            var ok = await db.Database.CanConnectAsync();
            return ok ? Results.Ok(new { db = "ok" }) : Results.Problem("Database not reachable");
        });

        app.MapGet("/ping", () => Results.Ok(new { status = "ok", time = DateTime.UtcNow }))
           .WithName("Ping")
           .WithSummary("Health check");
    }
}
