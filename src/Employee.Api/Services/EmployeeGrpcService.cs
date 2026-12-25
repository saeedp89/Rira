using EmployeeManagement.Application.Employees;
using EmployeeManagement.Application.Employees.Create;
using EmployeeManagement.Application.Employees.Delete;
using EmployeeManagement.Application.Employees.Get;
using EmployeeManagement.Application.Employees.Update;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Contracts;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace EmployeeManagement.Api.Services;

public class EmployeeGrpcService(IEmployeeApplicationService service) : EmployeeService.EmployeeServiceBase
{
    public override async Task<EmployeeResponse> GetEmployee(GetEmployeeRequest request, ServerCallContext context)
    {
        var query = new GetEmployeeQuery(request.Id);
        var employeeDto = await service.GetByIdAsync(query, context.CancellationToken);
        if (employeeDto is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Employee with Id {request.Id} not found."));
        }

        return new EmployeeResponse()
        {
            Employee = MapToProto(employeeDto)
        };
    }

    public override async Task<GetEmployeesResponse> GetEmployees(Empty request, ServerCallContext context)
    {
        var employees = await service.GetAllAsync(context.CancellationToken);
        var response = new GetEmployeesResponse();
        response.Employees.AddRange(employees.Select(MapToProto));
        return response;
    }

    public override async Task<EmployeeResponse> CreateEmployee(CreateEmployeeRequest request,
        ServerCallContext context)
    {
        var birthday = ParseDate(request.Birthday);
        try
        {
            var command = new CreateEmployeeCommand(
                request.FirstName,
                request.LastName,
                request.NationalCode,
                birthday
            );
            var employee = await service.CreateAsync(command, context.CancellationToken);
            return new EmployeeResponse()
            {
                Employee = MapToProto(employee),
            };
        }
        catch (Exception error)
        {
            throw InvalidArgument(error.Message);
        }
    }

    public override async Task<EmployeeResponse> UpdateEmployee(UpdateEmployeeRequest request,
        ServerCallContext context)
    {
        try
        {
            var birthday = ParseDate(request.Birthday);
            var command = new UpdateEmployeeCommand(request.Id, request.FirstName, request.LastName,
                request.NationalCode,
                birthday);
            var dto = await service.UpdateAsync(command, context.CancellationToken);
            if (dto is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Employee with Id {request.Id} not found."));
            }

            return new EmployeeResponse()
            {
                Employee = MapToProto(dto)
            };
        }
        catch (Exception e)
        {
            throw InvalidArgument(e.Message);
        }
    }

    public override async Task<Empty> DeleteEmployee(DeleteEmployeeRequest request, ServerCallContext context)
    {
        var result =
            await service.DeleteEmployeeAsync(new DeleteEmployeeCommand(request.Id), context.CancellationToken);
        if (!result)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Employee with Id {request.Id} not found."));
        }

        return new Empty();
    }

    private static Employee MapToProto(EmployeeDto dto)
    {
        return new Employee()
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            NationalCode = dto.NationalCode,
            Birthday = new Date()
            {
                Year = dto.Birthday.Value.Year,
                Month = dto.Birthday.Value.Month,
                Day = dto.Birthday.Value.Day
            }
        };
    }


    private static DateOnly ParseDate(Date? date)
    {
        if (date == null)
            throw InvalidArgument("Date is required.");
        try
        {
            return new DateOnly(date.Year, date.Month, date.Day);
        }
        catch (ArgumentOutOfRangeException)
        {
            throw InvalidArgument("Date is not valid.");
        }
    }

    private static RpcException InvalidArgument(string message)
    {
        return new RpcException(new Status(StatusCode.InvalidArgument, message));
    }
}