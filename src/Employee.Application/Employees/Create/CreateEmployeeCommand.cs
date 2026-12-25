namespace EmployeeManagement.Application.Employees.Create;

public record CreateEmployeeCommand(string FirstName,string LastName,string NationalCode, DateOnly Birthday);