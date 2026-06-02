using Solitaire.Domain.Entities;

public class CashBox : MainBaseEntity
{
    public string Name { get; set; }

    public decimal CurrentBalance { get; set; }
}