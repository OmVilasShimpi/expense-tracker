using System.Security.Claims;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this WebApplication app)
    {
        app.MapGet("/expenses/summary/monthly", async (
            ClaimsPrincipal userClaims,
            AppDbContext db,
            DateTime? from,
            DateTime? to) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var q = db.Expenses.AsNoTracking().Where(e => e.UserId == userId);
            if (from.HasValue) q = q.Where(e => e.Date >= from.Value);
            if (to.HasValue) q = q.Where(e => e.Date <= to.Value);

            var data = await q
                .GroupBy(e => new { e.Date.Year, e.Date.Month })
                .Select(g => new
                {
                    year = g.Key.Year,
                    month = g.Key.Month,
                    total = g.Sum(x => x.Amount),
                    count = g.Count()
                })
                .OrderBy(g => g.year).ThenBy(g => g.month)
                .ToListAsync();

            return Results.Ok(data);
        })
        .RequireAuthorization()
        .WithSummary("Monthly totals for the logged-in user");

        app.MapGet("/expenses/summary/category", async (
            ClaimsPrincipal userClaims,
            AppDbContext db,
            DateTime? from,
            DateTime? to) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var q = db.Expenses.AsNoTracking().Where(e => e.UserId == userId);
            if (from.HasValue) q = q.Where(e => e.Date >= from.Value);
            if (to.HasValue) q = q.Where(e => e.Date <= to.Value);

            var data = await q
                .GroupBy(e => e.Category)
                .Select(g => new
                {
                    category = (int)g.Key,
                    total = g.Sum(x => x.Amount),
                    count = g.Count()
                })
                .OrderByDescending(x => x.total)
                .ToListAsync();

            return Results.Ok(data);
        })
        .RequireAuthorization()
        .WithSummary("Totals by category for the logged-in user");
    }
}
