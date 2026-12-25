using EmployeeManagement.Contracts;

namespace EmployeeManagement.Client;

internal class UpdateEmployee
{
    public static void Main(EmployeeService.EmployeeServiceClient client)
    {
        var req = new UpdateEmployeeRequest();
        Console.Write("Id: ");
        req.Id = int.Parse(Console.ReadLine());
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
        var res=client.UpdateEmployee(req);
        Console.WriteLine("Employee updated.");
        Helper.DisplayEmployees(res.Employee);
    }
}