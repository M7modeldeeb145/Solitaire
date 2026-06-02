using Solitaire.Domain.Entities;

public class EmployeeCustody : MainBaseEntity
{
    public long EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public long AssetId { get; set; }
    public Asset Asset { get; set; }

    public DateTime AssignedDate { get; set; }

    public DateTime? ReturnedDate { get; set; }

    public string Status { get; set; }
}