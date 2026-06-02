using Solitaire.Domain.Entities;

public class Attendance : MainBaseEntity
{
    public long EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public DateTime CheckIn { get; set; }

    public DateTime CheckOut { get; set; }

    public double WorkHours { get; set; }
}