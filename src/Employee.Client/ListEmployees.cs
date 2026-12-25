using EmployeeManagement.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;

namespace EmployeeManagement.Client;

internal class ListEmployees
{
    public static void Main(EmployeeService.EmployeeServiceClient client)
    {
        var response = client.GetEmployees(new Empty(), default);
        Helper.DisplayEmployees(response.Employees);
    }
}