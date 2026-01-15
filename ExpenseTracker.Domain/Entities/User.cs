namespace ExpenseTracker.Domain.Entities;

public class User
{
    public int Id { get; set; }   // auto-increment by DB

    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
