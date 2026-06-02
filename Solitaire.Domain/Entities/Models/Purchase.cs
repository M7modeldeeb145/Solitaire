using Solitaire.Domain.Entities;

public class Purchase : MainBaseEntity
{
    public long SupplierId { get; set; }
    public Supplier Supplier { get; set; }

    public string InvoiceNumber { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal FinalTotal { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal RemainingAmount { get; set; }

    public ICollection<PurchaseItem> Items { get; set; }
}