using Solitaire.Domain.Entities;

public class Tax : MainBaseEntity
{
    public string Name { get; set; }

    public decimal Percentage { get; set; }

    public bool IsActive { get; set; }
}