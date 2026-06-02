using Solitaire.Domain.Entities;

public class RolePermission : MainBaseEntity
{
    public long RoleId { get; set; }
    public Role Role { get; set; }

    public long PermissionId { get; set; }
    public Permission Permission { get; set; }
}