using Microsoft.AspNetCore.Identity;

public class User : IdentityUser
{
    public string FullNameEn { get; set; }
    public string FullNameAr { get; set; }
    //public string Username { get; set; }
    //public string PasswordHash { get; set; }
    //public string Phone { get; set; }
    //public string Email { get; set; }
    public bool IsActive { get; set; }
    public long RoleId { get; set; }
    public Role Role { get; set; }
}