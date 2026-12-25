using EmployeeManagement.Contracts;

namespace EmployeeManagement.Client;

public static class Helper
{
    public static void DisplayEmployees(Employee employee)
    {
        DisplayEmployees([employee]);
    }

    public static void DisplayEmployees(IEnumerable<Employee> employees)
    {
        Console.WriteLine("{0,-5}{1,-20}{2,-20}{3,-20}{4,-20}", "Id", "First Name", "Last Name", "National Code",
            "Birth Date");
        foreach (var employee in employees)
        {
            var bd = new DateOnly(employee.Birthday.Year, employee.Birthday.Month, employee.Birthday.Day);
            Console.WriteLine(
                $"{employee.Id,-5}{employee.FirstName,-20}{employee.LastName,-20}{employee.NationalCode,-20}{bd.ToShortDateString(),-20}");
        }
    }
}