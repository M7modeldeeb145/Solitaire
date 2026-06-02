using Solitaire.Domain.Entities;

public class CashTransaction : MainBaseEntity
{
    public long CashBoxId { get; set; }
    public CashBox CashBox { get; set; }

    public CashTransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public string ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    public string Description { get; set; }
}