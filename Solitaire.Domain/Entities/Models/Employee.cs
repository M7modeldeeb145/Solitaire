using Solitaire.Domain.Entities;

public class Employee : MainBaseEntity
{
    public string FullName { get; set; }

    public string Phone { get; set; }

    public string NationalId { get; set; }

    public string Position { get; set; }

    public decimal Salary { get; set; }

    public DateTime HireDate { get; set; }
}