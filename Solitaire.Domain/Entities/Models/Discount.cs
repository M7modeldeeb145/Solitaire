using Solitaire.Domain.Entities;

public class Discount : MainBaseEntity
{
    public string Name { get; set; }

    public decimal Value { get; set; }

    public bool IsPercentage { get; set; }

    public bool IsManagerOnly { get; set; }

    public bool IsActive { get; set; }
}