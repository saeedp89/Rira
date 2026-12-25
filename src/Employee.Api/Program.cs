using EmployeeManagement.Api.Services;
using EmployeeManagement.Application;
using EmployeeManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddGrpc();
var app = builder.Build();
app.MapGrpcService<EmployeeGrpcService>();
app.MapGet("/", () => "Hello World!");

app.Run();
