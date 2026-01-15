namespace ExpenseTracker.Domain.Entities;

public enum ExpenseCategory
{
    Uncategorized = 0,
    Food = 1,
    Transport = 2,
    Housing = 3,
    Utilities = 4,
    Health = 5,
    Entertainment = 6,
    Education = 7,
    Shopping = 8,
    Travel = 9,
    Other = 99
}

public class Expense
{
    public int Id { get; set; }             // already int
    public int UserId { get; set; }         // <-- change from Guid to int

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "GBP";
    public string Description { get; set; } = string.Empty;
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Uncategorized;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
