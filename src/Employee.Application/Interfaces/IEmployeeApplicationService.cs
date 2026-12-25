using EmployeeManagement.Application.Employees;
using EmployeeManagement.Application.Employees.Create;
using EmployeeManagement.Application.Employees.Delete;
using EmployeeManagement.Application.Employees.Get;
using EmployeeManagement.Application.Employees.Update;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeApplicationService
{
    Task<EmployeeDto> CreateAsync(CreateEmployeeCommand command, CancellationToken token);
    Task<EmployeeDto?> GetByIdAsync(GetEmployeeQuery query, CancellationToken token);
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken token);
    Task<EmployeeDto?> UpdateAsync(UpdateEmployeeCommand command, CancellationToken token);
    Task<bool?> DeleteEmployeeCommand(DeleteEmployeeCommand command, CancellationToken token);
}