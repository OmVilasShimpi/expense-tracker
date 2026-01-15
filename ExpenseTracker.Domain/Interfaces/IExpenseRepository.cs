using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Domain.Interfaces;

public interface IExpenseRepository
{
    IEnumerable<Expense> GetAll();
    Expense? GetById(Guid id);
    void Add(Expense expense);
    void Update(Expense expense);
    void Delete(Guid id);
}
