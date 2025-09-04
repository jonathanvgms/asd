using App.Configuration;
using Infra.Configuration;
using Infra.Database;
using Serilog;

// Configurar Serilog desde appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
    .Build();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration)
                 .ReadFrom.Services(services));

// Usar Serilog como el proveedor de logging principal
builder.Host.UseSerilog();

// Configurar servicios básicos
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar servicios de las capas de la aplicación
builder.Services.AddApplicationServices();
builder.Services.AddApplicationConfiguration();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Configurar y inicializar la base de datos automáticamente
try
{
    await PostgreSqlConfiguration.SetupDatabaseAsync(app.Services);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Error during database setup");
    throw;
}

// Configurar middleware de logging de requests
app.UseSerilogRequestLogging();

// Configurar pipeline de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
