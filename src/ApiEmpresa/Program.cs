using ApiEmpresa.DTOs;
using ApiEmpresa.Middleware;
using ApiEmpresa.Repositories;
using ApiEmpresa.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddScoped<IValidator<EmpresaDto>, EmpresaValidator>();
builder.Services.AddSingleton<IEmpresaRepository, EmpresaRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseGatewayEnforcement();

app.MapControllers();

// Register with discovery service on startup
_ = Task.Run(async () =>
{
    await Task.Delay(5000); // Wait for discovery service to be ready
    try
    {
        using var client = new HttpClient();
        var registration = new
        {
            name = "ApiEmpresa",
            host = "apiempresa",
            port = 8080
        };
        await client.PostAsJsonAsync("http://apidiscovery:8080/api/discovery/register", registration);
        Console.WriteLine("Successfully registered with discovery service");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to register with discovery service: {ex.Message}");
    }
});

app.Run();
