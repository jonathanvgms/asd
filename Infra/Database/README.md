# Configuración de PostgreSQL - Lista de Bodas API

Este documento describe la configuración modularizada de PostgreSQL implementada en el proyecto Lista de Bodas API.

## 📁 Estructura de Archivos

```
Infra/
├── Configuration/
│   └── InfraStartup.cs                     # Configuración principal de infraestructura
└── Database/
    ├── PostgreSqlConfiguration.cs          # Configuración principal de PostgreSQL
    ├── PostgreSqlCommandInterceptor.cs     # Interceptor para logging de comandos
    ├── PostgreSqlServiceConfiguration.cs   # Servicios adicionales y factory
    ├── PostgreSqlMigrationConfiguration.cs # Manejo de migraciones y datos iniciales
    └── README.md                           # Esta documentación
```

## 🔧 Componentes de la Configuración

### 1. PostgreSqlConfiguration.cs

**Propósito**: Configuración principal del DbContext y PostgreSQL

**Características**:
- ✅ Configuración completa de Entity Framework Core con PostgreSQL
- ✅ Pooling de conexiones para mejor rendimiento
- ✅ Configuración de reintentos automáticos
- ✅ Logging configurado por ambiente
- ✅ Interceptores personalizados para monitoring
- ✅ Validación de cadenas de conexión

**Métodos principales**:
- `AddPostgreSqlDatabase()`: Configura DbContext con PostgreSQL
- `ApplyMigrationsAsync()`: Aplica migraciones automáticamente
- `InitializeDataAsync()`: Inicializa datos por defecto
- `CheckDatabaseConnectivityAsync()`: Verifica conectividad

### 2. PostgreSqlCommandInterceptor.cs

**Propósito**: Intercepta y registra comandos SQL para monitoring

**Funcionalidades**:
- ✅ Logging de comandos SQL ejecutados
- ✅ Medición de tiempo de ejecución
- ✅ Registro de errores con contexto
- ✅ Sanitización de comandos para logging seguro
- ✅ Diferentes niveles de logging según ambiente

### 3. PostgreSqlServiceConfiguration.cs

**Propósito**: Servicios adicionales y factory de conexiones

**Componentes**:
- **PostgreSqlConnectionConfiguration**: Configuración detallada de conexión
- **IPostgreSqlConnectionFactory**: Factory para crear conexiones
- **IPostgreSqlMetrics**: Sistema de métricas para monitoring

**Funcionalidades**:
- ✅ Factory pattern para conexiones
- ✅ Configuración granular de parámetros
- ✅ Sistema de métricas en tiempo real
- ✅ Configuración flexible desde appsettings

### 4. PostgreSqlMigrationConfiguration.cs

**Propósito**: Manejo avanzado de migraciones y datos iniciales

**Funcionalidades**:
- ✅ Aplicación automática de migraciones al inicio
- ✅ Logging detallado del proceso con emojis 🔄✅❌
- ✅ Inicialización condicional de datos por defecto
- ✅ Verificación de estado de la base de datos
- ✅ Rollback de migraciones (para desarrollo)
- ✅ Reporte de estado completo

## ⚙️ Configuración en appsettings.json

### Configuración Básica
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ListaDeBodas;Username=postgres;Password=admin123;Port=5432"
  }
}
```

### Configuración Avanzada (Opcional)
```json
{
  "PostgreSql": {
    "Host": "localhost",
    "Port": 5432,
    "Database": "ListaDeBodas",
    "Username": "postgres",
    "Password": "admin123",
    "SslMode": false,
    "ConnectionTimeout": 30,
    "CommandTimeout": 30,
    "MaxRetryCount": 5,
    "MaxRetryDelay": 10,
    "PoolSize": 1024,
    "EnableDetailedErrors": false,
    "EnableSensitiveDataLogging": false
  }
}
```

## 🚀 Uso en la Aplicación

### Registro en Program.cs
```csharp
// Configurar PostgreSQL Database
services.AddPostgreSqlDatabase(configuration);

// Configurar servicios adicionales PostgreSQL
services.AddPostgreSqlServices(configuration);

// Aplicar migraciones automáticamente
await PostgreSqlMigrationConfiguration.ApplyMigrationsAsync(app.Services, initializeData: true);
```

### Registro en InfraStartup.cs
```csharp
public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
{
    // Configure PostgreSQL Database
    services.AddPostgreSqlDatabase(configuration);

    // Configure additional PostgreSQL services
    services.AddPostgreSqlServices(configuration);

    // Register repositories
    AddRepositories(services);

    return services;
}
```

## 📊 Características Técnicas

### Configuración de DbContext
- **Provider**: Npgsql.EntityFrameworkCore.PostgreSQL 9.0
- **Pooling**: Habilitado con 1024 conexiones máximas
- **Reintentos**: 5 intentos con delay exponencial hasta 10 segundos
- **Timeout**: 30 segundos para conexión y comandos
- **Migraciones**: Assembly "Infra" configurado automáticamente

### Interceptores y Logging
- **Interceptor**: Personalizado para PostgreSQL
- **Logging**: Configurado por ambiente (Debug en Development)
- **Métricas**: Contador de conexiones, comandos y tiempos
- **Sanitización**: Comandos SQL truncados y limpiados para logs

### Manejo de Errores
- **Validación**: Cadenas de conexión validadas al startup
- **Reintentos**: Automáticos en errores transitorios
- **Logging**: Errores detallados con contexto
- **Graceful**: Manejo elegante de errores sin crashear

## 🔍 Sistema de Monitoring

### Métricas Disponibles
```csharp
var metrics = await postgreSqlMetrics.GetMetricsAsync();
// {
//   "connections_opened": 150,
//   "connections_closed": 145,
//   "commands_executed": 1250,
//   "commands_failed": 2,
//   "active_connections": 5,
//   "avg_command_duration_ms": 12.5,
//   "max_command_duration_ms": 125.0,
//   "min_command_duration_ms": 1.2
// }
```

### Estado de Base de Datos
```csharp
var status = await PostgreSqlMigrationConfiguration.GetDatabaseStatusAsync(serviceProvider);
Console.WriteLine(status.GetSummary()); // "✅ Base de datos completamente configurada"
```

## 🛠️ Desarrollo y Debugging

### Verificar Estado de Migraciones
```csharp
var status = await PostgreSqlMigrationConfiguration.GetDatabaseStatusAsync(serviceProvider);
Console.WriteLine($"Migraciones aplicadas: {status.AppliedMigrations.Count}");
Console.WriteLine($"Migraciones pendientes: {status.PendingMigrations.Count}");
```

### Rollback de Migraciones (Solo Desarrollo)
```csharp
await PostgreSqlMigrationConfiguration.RollbackMigrationAsync(serviceProvider, "20240101000000_PreviousMigration");
```

### Logs Detallados
Los logs incluyen emojis para fácil identificación:
- 🔄 Operaciones en progreso
- ✅ Operaciones exitosas  
- ❌ Errores críticos
- ⚠️ Advertencias
- ℹ️ Información general

## 📈 Optimizaciones Implementadas

### Performance
- **Connection Pooling**: Reutilización eficiente de conexiones
- **Prepared Statements**: Cacheo automático de consultas
- **Bulk Operations**: Optimizado para operaciones masivas
- **Lazy Loading**: Configurado según necesidades

### Escalabilidad
- **Retry Policy**: Manejo robusto de fallos temporales
- **Timeout Configuration**: Timeouts apropiados para diferentes escenarios
- **Resource Management**: Liberación automática de recursos
- **Monitoring**: Métricas para identificar cuellos de botella

### Seguridad
- **Connection String Validation**: Validación robusta de configuración
- **SQL Injection Protection**: Parámetros preparados automáticamente
- **Logging Sanitization**: Datos sensibles no se registran
- **SSL Support**: Configuración SSL/TLS disponible

## 🔧 Mantenimiento

### Agregar Nuevas Configuraciones
1. Modificar `PostgreSqlConnectionConfiguration` para nuevos parámetros
2. Actualizar `BuildConnectionString` en el factory
3. Documentar cambios en appsettings

### Agregar Nuevos Interceptores
1. Implementar `DbCommandInterceptor` o `DbConnectionInterceptor`
2. Registrar en `ConfigurePostgreSqlOptions`
3. Agregar logging apropiado

### Monitoring Adicional
1. Implementar nuevas métricas en `IPostgreSqlMetrics`
2. Agregar counters específicos para casos de uso
3. Configurar alertas basadas en métricas

Esta configuración modular proporciona una base sólida, escalable y mantenible para el manejo de PostgreSQL en el proyecto Lista de Bodas API.
