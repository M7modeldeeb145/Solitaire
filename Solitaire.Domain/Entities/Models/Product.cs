using Solitaire.Domain.Entities;

public class Product : MainBaseEntity
{
    public string Name { get; set; }

    public string SKU { get; set; }

    public string Barcode { get; set; }

    public decimal SalePrice { get; set; }

    public decimal CostPrice { get; set; }

    public decimal CurrentStock { get; set; }

    public decimal MinimumStock { get; set; }

    public bool IsService { get; set; }

    public bool IsActive { get; set; }

    public long CategoryId { get; set; }
    public Category Category { get; set; }
}