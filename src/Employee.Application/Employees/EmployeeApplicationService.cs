using EmployeeManagement.Application.Employees.Create;
using EmployeeManagement.Application.Employees.Delete;
using EmployeeManagement.Application.Employees.Get;
using EmployeeManagement.Application.Employees.Update;
using EmployeeManagement.Application.Interfaces;

namespace EmployeeManagement.Application.Employees;

public class EmployeeApplicationService(IEmployeeRepository repository) : IEmployeeApplicationService
{
    public async Task<EmployeeDto> CreateAsync(CreateEmployeeCommand command, CancellationToken token)
    {
        var employee = new Domain.Entities.Employee(command.FirstName, command.LastName, command.NationalCode,
            command.Birthday);
        await repository.AddAsync(employee, token);
        await repository.SaveChangesAsync(token);
        return MapToDto(employee);
    }

    private static EmployeeDto MapToDto(Domain.Entities.Employee employee)
    {
        return new EmployeeDto(employee.Id, employee.FirstName, employee.LastName, employee.NationalCode,
            employee.Birthday);
    }

    public async Task<EmployeeDto?> GetByIdAsync(GetEmployeeQuery query, CancellationToken token)
    {
        var employee = await repository.GetByIdAsync(query.Id, token);

        return employee is null ? null : MapToDto(employee);
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken token)
    {
        var employees = await repository.GetAllAsync(token);
        return employees.Select(MapToDto).ToList();
    }

    public async Task<EmployeeDto?> UpdateAsync(UpdateEmployeeCommand command, CancellationToken token)
    {
        var employee = await repository.GetByIdAsync(command.Id, token);
        if (employee is null)
            return null;
        employee.FirstName = command.FirstName;
        employee.LastName = command.LastName;
        employee.NationalCode = command.NationalCode;
        employee.Birthday = command.Birthday;
        repository.Update(employee);
        await repository.SaveChangesAsync(token);
        return MapToDto(employee);
    }

    public async Task<bool?> DeleteEmployeeCommand(DeleteEmployeeCommand command, CancellationToken token)
    {
        var employee = await repository.GetByIdAsync(command.Id, token);
        if (employee is null)
            return false;
        repository.Remove(employee);
        await repository.SaveChangesAsync(token);
        return true;
    }
}