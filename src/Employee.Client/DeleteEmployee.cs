using EmployeeManagement.Contracts;

namespace EmployeeManagement.Client;

internal class DeleteEmployee
{
    public static void Main(EmployeeService.EmployeeServiceClient client)
    {
        var req = new DeleteEmployeeRequest();
        Console.Write("Id: ");
        req.Id = int.Parse(Console.ReadLine());
        var response = client.DeleteEmployee(req);
        Console.WriteLine("Employee deleted successfully");
    }
}