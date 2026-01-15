using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // -------- Expense --------
        var expense = modelBuilder.Entity<Expense>();
        expense.HasKey(e => e.Id);
        expense.Property(e => e.Id).ValueGeneratedOnAdd();
        expense.Property(e => e.Amount).HasColumnType("decimal(18,2)");

        // FK: Expense.UserId -> User.Id
        expense.Property(e => e.UserId).IsRequired();
        expense
            .HasOne<User>()                // no nav props yet
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        expense.HasIndex(e => e.UserId);
        expense.HasIndex(e => e.Date);

        // -------- User --------
        var user = modelBuilder.Entity<User>();
        user.HasKey(u => u.Id);
        user.Property(u => u.Id).ValueGeneratedOnAdd();
        user.Property(u => u.Email).HasMaxLength(256).IsRequired();
        user.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
        user.HasIndex(u => u.Email).IsUnique(); // unique email
    }
}
