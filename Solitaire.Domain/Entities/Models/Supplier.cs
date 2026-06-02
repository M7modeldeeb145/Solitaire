using Solitaire.Domain.Entities;

public class Supplier : MainBaseEntity
{
    public string Name { get; set; }

    public string Phone { get; set; }

    public string Address { get; set; }

    public string TaxNumber { get; set; }
}