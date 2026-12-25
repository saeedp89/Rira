using EmployeeManagement.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;

namespace EmployeeManagement.Client;

internal class Program
{
    public static void Main(string[] args)
    {
        bool stopping = false;
        using var channel = GrpcChannel.ForAddress("https://localhost:7055");
        var client = new EmployeeService.EmployeeServiceClient(channel);
        while (!stopping)
        {
            Console.WriteLine("Options:");
            Console.WriteLine("  -L: List all employees");
            Console.WriteLine("  -A: Add an employee");
            Console.WriteLine("  -S: Show an employee");
            Console.WriteLine("  -U: Update an employee");
            Console.WriteLine("  -D: Delete an employee");
            Console.WriteLine("  -Q: Quit");
            Console.Write("Action?");
            Console.Out.Flush();
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine();
            try
            {
                switch (choice)
                {
                    case 'A':
                    case 'a':
                        AddEmployee.Main(client);
                        break;
                    case 'S':
                    case 's':
                        ShowEmployee.Main(client);
                        break;
                    case 'L':
                    case 'l':
                        ListEmployees.Main(client);
                        break;
                    case 'U':
                    case 'u':
                        UpdateEmployee.Main(client);
                        break;
                    case 'D':
                    case 'd':
                        DeleteEmployee.Main(client);
                        break;
                    case 'Q':
                    case 'q':
                        stopping = true;
                        break;
                    default:
                        Console.WriteLine("Unknown option: {0}", choice);
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception executing action: {0}", e);
            }

            Console.WriteLine();
        }
    }
}

// using (var channel = GrpcChannel.ForAddress("https://localhost:7055"))
// {
//     var client = new EmployeeService.EmployeeServiceClient(channel);
//     var response = await client.GetEmployeesAsync(new Empty(), default);
//     foreach (var responseEmployee in response.Employees)
//     {
//         Console.WriteLine($"{responseEmployee.FirstName} {responseEmployee.LastName}");
//     }
// }