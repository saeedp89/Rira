namespace EmployeeManagement.Application.Employees.Update;

public record UpdateEmployeeCommand(long Id,string FirstName,string LastName,string NationalCode,DateOnly Birthday);