using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Infra.Data;

namespace Infra.Database;

/// <summary>
/// Configuración y manejo de migraciones de PostgreSQL
/// </summary>
public static class PostgreSqlMigrationConfiguration
{
    /// <summary>
    /// Aplica migraciones automáticamente al inicio de la aplicación
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <param name="initializeData">Si se deben inicializar datos por defecto</param>
    /// <returns>Task de la operación</returns>
    public static async Task ApplyMigrationsAsync(IServiceProvider serviceProvider, bool initializeData = true)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("🔄 Iniciando verificación de migraciones de base de datos...");

            // Verificar conectividad
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                logger.LogError("❌ No se puede conectar a la base de datos PostgreSQL");
                throw new InvalidOperationException("No se puede establecer conexión con PostgreSQL");
            }

            logger.LogInformation("✅ Conexión a PostgreSQL establecida exitosamente");

            // Verificar migraciones pendientes
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();

            logger.LogInformation("📊 Estado de migraciones:");
            logger.LogInformation("   - Migraciones aplicadas: {AppliedCount}", appliedMigrations.Count());
            logger.LogInformation("   - Migraciones pendientes: {PendingCount}", pendingMigrations.Count());

            if (pendingMigrations.Any())
            {
                logger.LogInformation("🔄 Aplicando {Count} migraciones pendientes:", pendingMigrations.Count());

                foreach (var migration in pendingMigrations)
                {
                    logger.LogInformation("   - {Migration}", migration);
                }

                await context.Database.MigrateAsync();
                logger.LogInformation("✅ Migraciones aplicadas exitosamente");
            }
            else
            {
                logger.LogInformation("✅ Base de datos actualizada, no hay migraciones pendientes");
            }

            // Inicializar datos por defecto si es necesario
            if (initializeData)
            {
                await InitializeDefaultDataAsync(context, logger);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error aplicando migraciones de base de datos: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Inicializa datos por defecto en la base de datos
    /// </summary>
    /// <param name="context">Contexto de base de datos</param>
    /// <param name="logger">Logger para registro</param>
    /// <returns>Task de la operación</returns>
    private static async Task InitializeDefaultDataAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("🔄 Inicializando datos por defecto...");

            // Verificar si ya existen datos
            var existingRoles = await context.Roles.AnyAsync();
            var existingUsers = await context.Users.AnyAsync();

            if (!existingRoles)
            {
                logger.LogInformation("🔄 Creando roles por defecto...");
                await DbInitializer.InitializeAsync(context);
                logger.LogInformation("✅ Roles por defecto creados");
            }
            else
            {
                logger.LogInformation("ℹ️ Roles ya existen, omitiendo creación");
            }

            if (!existingUsers)
            {
                logger.LogInformation("🔄 Creando usuario administrador por defecto...");
                await DbInitializer.CreateDefaultAdminAsync(context);
                logger.LogInformation("✅ Usuario administrador creado");
            }
            else
            {
                logger.LogInformation("ℹ️ Usuarios ya existen, omitiendo creación de admin");
            }

            logger.LogInformation("✅ Inicialización de datos completada");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error durante inicialización de datos: {Message}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Verifica el estado de la base de datos
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Información del estado</returns>
    public static async Task<DatabaseStatus> GetDatabaseStatusAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var status = new DatabaseStatus();

        try
        {
            // Verificar conectividad
            status.CanConnect = await context.Database.CanConnectAsync();

            if (status.CanConnect)
            {
                // Obtener información de migraciones
                status.AppliedMigrations = (await context.Database.GetAppliedMigrationsAsync()).ToList();
                status.PendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();

                // Verificar tablas
                try
                {
                    status.TablesExist = await context.Users.AnyAsync();
                }
                catch
                {
                    status.TablesExist = false;
                }

                // Contar registros si las tablas existen
                if (status.TablesExist)
                {
                    status.UserCount = await context.Users.CountAsync();
                    status.RoleCount = await context.Roles.CountAsync();
                    status.UserRoleCount = await context.UserRoles.CountAsync();
                }
            }
        }
        catch (Exception ex)
        {
            status.LastError = ex.Message;
        }

        return status;
    }

    /// <summary>
    /// Revierte la última migración aplicada
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <param name="targetMigration">Migración objetivo (opcional)</param>
    /// <returns>Task de la operación</returns>
    public static async Task RollbackMigrationAsync(IServiceProvider serviceProvider, string? targetMigration = null)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogWarning("⚠️ Iniciando rollback de migración...");

            var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();

            if (!appliedMigrations.Any())
            {
                logger.LogInformation("ℹ️ No hay migraciones aplicadas para revertir");
                return;
            }

            if (string.IsNullOrEmpty(targetMigration))
            {
                // Revertir a la migración anterior
                var migrationsArray = appliedMigrations.ToArray();
                if (migrationsArray.Length > 1)
                {
                    targetMigration = migrationsArray[^2]; // Penúltima migración
                }
                else
                {
                    logger.LogWarning("⚠️ Solo hay una migración aplicada. El rollback eliminará todas las tablas.");
                    targetMigration = "0"; // Revertir completamente
                }
            }

            logger.LogWarning("⚠️ Revirtiendo a migración: {Target}", targetMigration);

            await context.Database.MigrateAsync(targetMigration);

            logger.LogInformation("✅ Rollback completado exitosamente");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error durante rollback: {Message}", ex.Message);
            throw;
        }
    }
}

/// <summary>
/// Información del estado de la base de datos
/// </summary>
public class DatabaseStatus
{
    public bool CanConnect { get; set; }
    public bool TablesExist { get; set; }
    public List<string> AppliedMigrations { get; set; } = new();
    public List<string> PendingMigrations { get; set; } = new();
    public int UserCount { get; set; }
    public int RoleCount { get; set; }
    public int UserRoleCount { get; set; }
    public string? LastError { get; set; }

    /// <summary>
    /// Indica si la base de datos está completamente configurada
    /// </summary>
    public bool IsFullyConfigured => CanConnect && TablesExist && !PendingMigrations.Any();

    /// <summary>
    /// Indica si la base de datos necesita migraciones
    /// </summary>
    public bool NeedsMigrations => CanConnect && PendingMigrations.Any();

    /// <summary>
    /// Indica si la base de datos tiene datos iniciales
    /// </summary>
    public bool HasInitialData => UserCount > 0 && RoleCount > 0;

    /// <summary>
    /// Obtiene un resumen del estado
    /// </summary>
    public string GetSummary()
    {
        if (!string.IsNullOrEmpty(LastError))
            return $"❌ Error: {LastError}";

        if (!CanConnect)
            return "❌ No se puede conectar a la base de datos";

        if (!TablesExist)
            return "⚠️ Base de datos sin inicializar";

        if (NeedsMigrations)
            return $"⚠️ {PendingMigrations.Count} migraciones pendientes";

        if (!HasInitialData)
            return "⚠️ Sin datos iniciales";

        return "✅ Base de datos completamente configurada";
    }
}
