using Solitaire.Domain.Entities;

public class Asset : MainBaseEntity
{
    public string Name { get; set; }

    public string AssetCode { get; set; }

    public string SerialNumber { get; set; }

    public DateTime PurchaseDate { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal CurrentValue { get; set; }

    public string Status { get; set; }
}