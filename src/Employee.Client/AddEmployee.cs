using EmployeeManagement.Contracts;

namespace EmployeeManagement.Client;

internal class AddEmployee
{
    public static void Main(EmployeeService.EmployeeServiceClient client)
    {
        var req = new CreateEmployeeRequest();
        Console.Write("First Name: ");
        req.FirstName = Console.ReadLine();
        Console.Write("Last Name: ");
        req.LastName = Console.ReadLine();
        Console.Write("National Code: ");
        req.NationalCode = Console.ReadLine();
        req.Birthday = new Date();
        Console.WriteLine("Birth Date: ");
        
        Console.Write("Year: ");
        req.Birthday.Year = int.Parse(Console.ReadLine());
        Console.Write("Month: ");
        req.Birthday.Month = int.Parse(Console.ReadLine());
        Console.Write("Day: ");
        req.Birthday.Day = int.Parse(Console.ReadLine());
        var created = client.CreateEmployee(req);
        Console.WriteLine("Employee created successfully");
        Helper.DisplayEmployees(created.Employee);
        
    }
}