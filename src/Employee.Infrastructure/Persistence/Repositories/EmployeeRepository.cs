using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Persistence.Repositories;

public class EmployeeRepository(EmployeeDbContext dbContext) : IEmployeeRepository
{
    public async Task<Employee?> GetByIdAsync(long id, CancellationToken token)
    {
        return await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == id, token);
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken token)
    {
        return await dbContext.Employees.AsNoTracking().ToListAsync(token);
    }

    public async Task AddAsync(Employee employee, CancellationToken token)
    {
        await dbContext.Employees.AddAsync(employee, token);
    }

    public async Task SaveChangesAsync(CancellationToken token)
    {
        await dbContext.SaveChangesAsync(token);
    }

    public void Update(Employee entity)
    {
        dbContext.Employees.Update(entity);
    }

    public void Remove(Employee employee)
    {
        dbContext.Employees.Remove(employee);
    }
}