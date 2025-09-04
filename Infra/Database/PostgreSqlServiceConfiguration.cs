using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infra.Database;

/// <summary>
/// Configuración específica para conexiones PostgreSQL
/// </summary>
public class PostgreSqlConnectionConfiguration
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool SslMode { get; set; } = false;
    public int ConnectionTimeout { get; set; } = 30;
    public int CommandTimeout { get; set; } = 30;
    public int MaxRetryCount { get; set; } = 5;
    public int MaxRetryDelay { get; set; } = 10;
    public int PoolSize { get; set; } = 1024;
    public bool EnableDetailedErrors { get; set; } = false;
    public bool EnableSensitiveDataLogging { get; set; } = false;
}

/// <summary>
/// Configuración de servicios relacionados con PostgreSQL
/// </summary>
public static class PostgreSqlServiceConfiguration
{
    /// <summary>
    /// Configura servicios adicionales relacionados con PostgreSQL
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="configuration">Configuración de la aplicación</param>
    /// <returns>Colección de servicios configurada</returns>
    public static IServiceCollection AddPostgreSqlServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar opciones de conexión
        services.Configure<PostgreSqlConnectionConfiguration>(
            options => configuration.GetSection("PostgreSql").Bind(options));

        // Registrar factory de conexiones
        services.AddSingleton<IPostgreSqlConnectionFactory, PostgreSqlConnectionFactory>();

        // Configurar monitoring y métricas
        services.AddSingleton<IPostgreSqlMetrics, PostgreSqlMetrics>();

        return services;
    }
}

/// <summary>
/// Factory para crear conexiones PostgreSQL
/// </summary>
public interface IPostgreSqlConnectionFactory
{
    Task<Npgsql.NpgsqlConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
    string GetConnectionString();
}

/// <summary>
/// Implementación del factory de conexiones PostgreSQL
/// </summary>
public class PostgreSqlConnectionFactory : IPostgreSqlConnectionFactory
{
    private readonly PostgreSqlConnectionConfiguration _config;
    private readonly string _connectionString;

    public PostgreSqlConnectionFactory(IOptions<PostgreSqlConnectionConfiguration> config, IConfiguration configuration)
    {
        _config = config.Value;
        _connectionString = BuildConnectionString(configuration);
    }

    /// <summary>
    /// Crea una nueva conexión PostgreSQL
    /// </summary>
    public async Task<Npgsql.NpgsqlConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new Npgsql.NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    /// <summary>
    /// Obtiene la cadena de conexión configurada
    /// </summary>
    public string GetConnectionString() => _connectionString;

    /// <summary>
    /// Construye la cadena de conexión basada en la configuración
    /// </summary>
    private string BuildConnectionString(IConfiguration configuration)
    {
        // Intentar obtener desde configuration primero
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(connectionString))
        {
            return connectionString;
        }

        // Construir desde configuración individual
        var builder = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = _config.Host,
            Port = _config.Port,
            Database = _config.Database,
            Username = _config.Username,
            Password = _config.Password,
            SslMode = _config.SslMode ? Npgsql.SslMode.Require : Npgsql.SslMode.Prefer,
            Timeout = _config.ConnectionTimeout,
            CommandTimeout = _config.CommandTimeout,
            Pooling = true,
            MaxPoolSize = _config.PoolSize
        };

        return builder.ConnectionString;
    }
}

/// <summary>
/// Interfaz para métricas de PostgreSQL
/// </summary>
public interface IPostgreSqlMetrics
{
    void RecordConnectionOpened();
    void RecordConnectionClosed();
    void RecordCommandExecuted(TimeSpan duration);
    void RecordCommandFailed();
    Task<Dictionary<string, object>> GetMetricsAsync();
}

/// <summary>
/// Implementación de métricas para PostgreSQL
/// </summary>
public class PostgreSqlMetrics : IPostgreSqlMetrics
{
    private long _connectionsOpened;
    private long _connectionsClosed;
    private long _commandsExecuted;
    private long _commandsFailed;
    private readonly List<TimeSpan> _recentCommandDurations = new();
    private readonly object _lock = new();

    public void RecordConnectionOpened()
    {
        Interlocked.Increment(ref _connectionsOpened);
    }

    public void RecordConnectionClosed()
    {
        Interlocked.Increment(ref _connectionsClosed);
    }

    public void RecordCommandExecuted(TimeSpan duration)
    {
        Interlocked.Increment(ref _commandsExecuted);

        lock (_lock)
        {
            _recentCommandDurations.Add(duration);

            // Mantener solo las últimas 1000 mediciones
            if (_recentCommandDurations.Count > 1000)
            {
                _recentCommandDurations.RemoveAt(0);
            }
        }
    }

    public void RecordCommandFailed()
    {
        Interlocked.Increment(ref _commandsFailed);
    }

    public Task<Dictionary<string, object>> GetMetricsAsync()
    {
        var metrics = new Dictionary<string, object>
        {
            ["connections_opened"] = _connectionsOpened,
            ["connections_closed"] = _connectionsClosed,
            ["commands_executed"] = _commandsExecuted,
            ["commands_failed"] = _commandsFailed,
            ["active_connections"] = _connectionsOpened - _connectionsClosed
        };

        lock (_lock)
        {
            if (_recentCommandDurations.Count > 0)
            {
                metrics["avg_command_duration_ms"] = _recentCommandDurations.Average(d => d.TotalMilliseconds);
                metrics["max_command_duration_ms"] = _recentCommandDurations.Max(d => d.TotalMilliseconds);
                metrics["min_command_duration_ms"] = _recentCommandDurations.Min(d => d.TotalMilliseconds);
            }
        }

        return Task.FromResult(metrics);
    }
}
