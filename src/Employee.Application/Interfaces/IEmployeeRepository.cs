using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(long id,CancellationToken token);
    Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken token);
    Task AddAsync(Employee employee, CancellationToken token);
    Task SaveChangesAsync(CancellationToken token);
    void Update(Employee entity);
    void Remove(Employee employee);
}