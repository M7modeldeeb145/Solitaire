using Solitaire.Domain.Entities;

public class InventoryTransaction : MainBaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; }

    public InventoryTransactionType TransactionType { get; set; }

    public decimal Quantity { get; set; }

    public decimal BeforeQuantity { get; set; }

    public decimal AfterQuantity { get; set; }

    public string ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    public string Notes { get; set; }
}