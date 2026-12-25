using EmployeeManagement.Contracts;

namespace EmployeeManagement.Client;

internal class ShowEmployee
{
    public static void Main(EmployeeService.EmployeeServiceClient client)
    {
        Console.Write("Enter employee id: ");
        int id = int.Parse(Console.ReadLine());
        var employeeResponse = client.GetEmployee(new GetEmployeeRequest() { Id = id });
        Helper.DisplayEmployees(employeeResponse.Employee);
    }
}