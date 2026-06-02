using Solitaire.Domain.Entities;

public class PurchaseItem : MainBaseEntity
{
    public long PurchaseId { get; set; }
    public Purchase Purchase { get; set; }

    public long ProductId { get; set; }
    public Product Product { get; set; }

    public decimal Quantity { get; set; }

    public decimal CostPrice { get; set; }

    public decimal TotalPrice { get; set; }
}