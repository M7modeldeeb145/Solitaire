using Solitaire.Domain.Entities;
public class Permission : MainBaseEntity
{
    public string Name { get; set; }
    public string Key { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; }
}