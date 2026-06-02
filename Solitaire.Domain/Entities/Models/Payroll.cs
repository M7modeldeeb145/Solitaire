using Solitaire.Domain.Entities;

public class Payroll : MainBaseEntity
{
    public long EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public decimal BasicSalary { get; set; }

    public decimal Bonuses { get; set; }

    public decimal Deductions { get; set; }

    public decimal NetSalary { get; set; }

    public DateTime PaidAt { get; set; }
}