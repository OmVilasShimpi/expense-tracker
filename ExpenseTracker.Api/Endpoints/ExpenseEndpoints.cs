using System.Security.Claims;
using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Api.Errors;
using ExpenseTracker.Api.Filters;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Endpoints;

public static class ExpenseEndpoints
{
    public static void MapExpenseEndpoints(this WebApplication app)
    {
        // --------------------
        // Expenses (user-scoped + filtering + paging)
        // --------------------
        app.MapGet("/expenses", async (
            ClaimsPrincipal userClaims,
            AppDbContext db,
            DateTime? from,
            DateTime? to,
            int? category,
            int page = 1,
            int pageSize = 10) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var query = db.Expenses.AsNoTracking().Where(e => e.UserId == userId);

            if (from.HasValue) query = query.Where(e => e.Date >= from.Value);
            if (to.HasValue) query = query.Where(e => e.Date <= to.Value);

            if (category.HasValue)
            {
                if (!Enum.IsDefined(typeof(ExpenseCategory), category.Value))
                    throw new BadRequestException("Invalid category.");

                query = query.Where(e => (int)e.Category == category.Value);
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(e => e.Date).ThenByDescending(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ExpenseReadDto(
                    e.Id, e.UserId, e.Amount, e.Currency, e.Description,
                    (int)e.Category, e.Date, e.CreatedAt, e.UpdatedAt))
                .ToListAsync();

            return Results.Ok(new
            {
                page,
                pageSize,
                total,
                totalPages = (int)Math.Ceiling(total / (double)pageSize),
                items
            });
        })
        .RequireAuthorization()
        .WithSummary("List my expenses with filtering and paging");

        app.MapGet("/expenses/{id:int}", async (int id, ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var e = await db.Expenses.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (e is null) throw new NotFoundException("Expense not found.");

            return Results.Ok(new ExpenseReadDto(
                e.Id, e.UserId, e.Amount, e.Currency, e.Description,
                (int)e.Category, e.Date, e.CreatedAt, e.UpdatedAt));
        })
        .RequireAuthorization()
        .WithSummary("Get a single expense belonging to me");

        app.MapPost("/expenses", async (ExpenseCreateDto dto, ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var entity = new Expense
            {
                UserId = userId,
                Amount = dto.Amount,
                Currency = dto.Currency,
                Description = dto.Description,
                Category = (ExpenseCategory)dto.Category,
                Date = dto.Date,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await db.Expenses.AddAsync(entity);
            await db.SaveChangesAsync();

            return Results.Created($"/expenses/{entity.Id}", new ExpenseReadDto(
                entity.Id, entity.UserId, entity.Amount, entity.Currency, entity.Description,
                (int)entity.Category, entity.Date, entity.CreatedAt, entity.UpdatedAt));
        })
        .AddEndpointFilter(new ValidateFilter<ExpenseCreateDto>())
        .RequireAuthorization()
        .RequireRateLimiting("writes")
        .WithSummary("Create a new expense (scoped to me)");

        app.MapPut("/expenses/{id:int}", async (int id, ExpenseUpdateDto dto, ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var e = await db.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (e is null) throw new NotFoundException("Expense not found.");

            e.Amount = dto.Amount;
            e.Currency = dto.Currency;
            e.Description = dto.Description;
            e.Category = (ExpenseCategory)dto.Category;
            e.Date = dto.Date;
            e.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return Results.Ok(new ExpenseReadDto(
                e.Id, e.UserId, e.Amount, e.Currency, e.Description,
                (int)e.Category, e.Date, e.CreatedAt, e.UpdatedAt));
        })
        .AddEndpointFilter(new ValidateFilter<ExpenseUpdateDto>())
        .RequireAuthorization()
        .RequireRateLimiting("writes")
        .WithSummary("Update my expense");

        app.MapDelete("/expenses/{id:int}", async (int id, ClaimsPrincipal userClaims, AppDbContext db) =>
        {
            var userId = EndpointHelpers.GetUserId(userClaims);

            var e = await db.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (e is null) throw new NotFoundException("Expense not found.");

            db.Expenses.Remove(e);
            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .RequireAuthorization()
        .RequireRateLimiting("writes")
        .WithSummary("Delete my expense");
    }
}
