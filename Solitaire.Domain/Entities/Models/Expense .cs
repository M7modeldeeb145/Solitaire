using Solitaire.Domain.Entities;

public class Expense : MainBaseEntity
{
    public long ExpenseCategoryId { get; set; }
    public ExpenseCategory ExpenseCategory { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; }

    public DateTime ExpenseDate { get; set; }
}