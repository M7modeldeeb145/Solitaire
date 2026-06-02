using Solitaire.Domain.Entities;

public class Role : MainBaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }

    public ICollection<User> Users { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; }
}