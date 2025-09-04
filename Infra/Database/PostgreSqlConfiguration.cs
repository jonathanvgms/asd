using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Infra.Data;
using Npgsql;

namespace Infra.Database;

/// <summary>
/// Configuración principal de PostgreSQL para el proyecto
/// </summary>
public static class PostgreSqlConfiguration
{
    /// <summary>
    /// Configura los servicios de PostgreSQL
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="configuration">Configuración de la aplicación</param>
    /// <returns>Colección de servicios configurada</returns>
    public static IServiceCollection AddPostgreSqlDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        // Obtener y validar la cadena de conexión
        var connectionString = GetValidatedConnectionString(configuration);

        // Configurar DbContext con PostgreSQL (SOLO UNO - usando DbContext para compatibilidad con Entity Framework Tools)
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            ConfigurePostgreSqlOptions(options, connectionString);
        });

        // Configurar healthchecks para PostgreSQL
        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: "postgresql", tags: new[] { "db", "postgresql" });

        return services;
    }

    /// <summary>
    /// Configura las opciones específicas de PostgreSQL
    /// </summary>
    /// <param name="options">Opciones de DbContext</param>
    /// <param name="connectionString">Cadena de conexión</param>
    private static void ConfigurePostgreSqlOptions(DbContextOptionsBuilder options, string connectionString)
    {
        options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            // Configurar assembly de migraciones
            npgsqlOptions.MigrationsAssembly("Infra");

            // Configurar reintentos automáticos
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorCodesToAdd: new[] { "57P01" }); // Código para pérdida de conexión

            // Configurar timeout de comandos
            npgsqlOptions.CommandTimeout(30);

            // Nota: Configuraciones adicionales específicas de PostgreSQL se pueden agregar aquí
            // npgsqlOptions.MapEnum<LogLevel>("log_level");
        });

        // Configurar logging
        options.UseLoggerFactory(LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Information);
        }));

        // Configuraciones según ambiente
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

        if (isDevelopment)
        {
            options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.LogTo(Console.WriteLine, LogLevel.Information);
        }
        else
        {
            options.EnableSensitiveDataLogging(false);
            options.EnableDetailedErrors(false);
        }

        // Configurar interceptores personalizados
        options.AddInterceptors(new PostgreSqlCommandInterceptor());
    }

    /// <summary>
    /// Valida y obtiene la cadena de conexión
    /// </summary>
    /// <param name="configuration">Configuración de la aplicación</param>
    /// <returns>Cadena de conexión validada</returns>
    private static string GetValidatedConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found in configuration. " +
                "Please ensure it's properly configured in appsettings.json");
        }

        // Validar formato de la cadena de conexión
        try
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString);

            if (string.IsNullOrEmpty(builder.Host))
                throw new ArgumentException("Host is required in connection string");

            if (string.IsNullOrEmpty(builder.Database))
                throw new ArgumentException("Database name is required in connection string");

            if (string.IsNullOrEmpty(builder.Username))
                throw new ArgumentException("Username is required in connection string");

            return connectionString;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Invalid PostgreSQL connection string format: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Asegura que la base de datos existe, la crea si no existe
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Task de la operación</returns>
    public static async Task EnsureDatabaseExistsAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        try
        {
            logger.LogInformation("Checking if database exists...");

            // Intentar conectar a la base de datos
            var canConnect = await context.Database.CanConnectAsync();

            if (canConnect)
            {
                logger.LogInformation("Database already exists and is accessible.");
                return;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning("Cannot connect to database, attempting to create it. Error: {Message}", ex.Message);
        }

        try
        {
            // Crear la base de datos si no existe
            logger.LogInformation("Creating database...");

            var connectionString = GetValidatedConnectionString(configuration);
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            var databaseName = builder.Database;

            // Conectar a la base de datos 'postgres' para crear la nueva base de datos
            builder.Database = "postgres";
            var masterConnectionString = builder.ToString();

            using var masterConnection = new NpgsqlConnection(masterConnectionString);
            await masterConnection.OpenAsync();

            // Verificar si la base de datos ya existe
            var checkDbCommand = new NpgsqlCommand($"SELECT 1 FROM pg_database WHERE datname = '{databaseName}'", masterConnection);
            var dbExists = await checkDbCommand.ExecuteScalarAsync();

            if (dbExists == null)
            {
                // Crear la base de datos
                var createDbCommand = new NpgsqlCommand($"CREATE DATABASE \"{databaseName}\"", masterConnection);
                await createDbCommand.ExecuteNonQueryAsync();
                logger.LogInformation("Database '{DatabaseName}' created successfully.", databaseName);
            }
            else
            {
                logger.LogInformation("Database '{DatabaseName}' already exists.", databaseName);
            }

            await masterConnection.CloseAsync();

            // Verificar que ahora podemos conectar a la base de datos
            var newCanConnect = await context.Database.CanConnectAsync();
            if (newCanConnect)
            {
                logger.LogInformation("Successfully connected to database '{DatabaseName}'.", databaseName);
            }
            else
            {
                throw new InvalidOperationException($"Failed to connect to database '{databaseName}' after creation.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating database: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Aplica migraciones automáticamente
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Task de la operación</returns>
    public static async Task ApplyMigrationsAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("Starting database migration...");

            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation("Found {Count} pending migrations: {Migrations}",
                    pendingMigrations.Count(), string.Join(", ", pendingMigrations));

                await context.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("No pending migrations found.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error applying database migrations: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Inicializa datos por defecto en la base de datos
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Task de la operación</returns>
    public static async Task InitializeDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("Starting database initialization...");

            // Inicializar datos por defecto
            await DbInitializer.InitializeAsync(context);
            await DbInitializer.CreateDefaultAdminAsync(context);

            logger.LogInformation("Database initialization completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during database initialization: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Configura y inicializa completamente la base de datos
    /// Crea la BD si no existe, aplica migraciones e inicializa datos
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Task de la operación</returns>
    public static async Task SetupDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("Starting complete database setup...");

            // 1. Asegurar que la base de datos existe
            await EnsureDatabaseExistsAsync(serviceProvider);

            // 2. Aplicar migraciones
            await ApplyMigrationsAsync(serviceProvider);

            // 3. Inicializar datos por defecto
            await InitializeDataAsync(serviceProvider);

            logger.LogInformation("Database setup completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during database setup: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Verifica la conectividad con PostgreSQL
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>True si la conexión es exitosa</returns>
    public static async Task<bool> CheckDatabaseConnectivityAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("Checking database connectivity...");

            await context.Database.CanConnectAsync();

            logger.LogInformation("Database connectivity check successful.");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database connectivity check failed: {Message}", ex.Message);
            return false;
        }
    }
}
