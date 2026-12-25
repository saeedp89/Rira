using EmployeeManagement.Application.Employees;
using EmployeeManagement.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Application;

public static class DependencyHandler
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeApplicationService, EmployeeApplicationService>();
        return services;
    }
    
}