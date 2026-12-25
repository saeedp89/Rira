namespace EmployeeManagement.Application.Employees;

public record EmployeeDto(long Id, string? FirstName, string? LastName, string? NationalCode, DateOnly? Birthday);