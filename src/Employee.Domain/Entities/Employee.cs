namespace EmployeeManagement.Domain.Entities;

public class Employee
{
    private Employee()
    {
    }

    public Employee(string firstName, string lastName, string nationalCode, DateOnly birthday)
    {
        FirstName = firstName;
        LastName = lastName;
        NationalCode = nationalCode;
        Birthday = birthday;
    }

    public long Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? NationalCode { get; set; }
    public DateOnly? Birthday { get; set; }
}