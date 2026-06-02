using Solitaire.Domain.Entities;

public class Category : MainBaseEntity
{
    public string Name { get; set; }

    public ICollection<Product> Products { get; set; }
}