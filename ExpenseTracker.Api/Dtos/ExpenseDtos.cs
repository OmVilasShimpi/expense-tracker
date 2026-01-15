namespace ExpenseTracker.Api.Dtos;

public record ExpenseReadDto(
    int Id,
    int UserId,
    decimal Amount,
    string Currency,
    string Description,
    int Category,
    DateTime Date,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record ExpenseCreateDto
{
    // Removed UserId – we take it from JWT
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "GBP";
    public string Description { get; init; } = string.Empty;
    public int Category { get; init; } = 0;
    public DateTime Date { get; init; } = DateTime.UtcNow;
}

public record ExpenseUpdateDto
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "GBP";
    public string Description { get; init; } = string.Empty;
    public int Category { get; init; } = 0;
    public DateTime Date { get; init; } = DateTime.UtcNow;
}


