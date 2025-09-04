# 🗄️ Configuración Automática de PostgreSQL

## ✅ **Configuración Implementada**

La aplicación ahora tiene configuración **completamente automática** de PostgreSQL que:

1. **🔍 Verifica si la base de datos existe**
2. **🔨 Crea la base de datos si no existe**
3. **📦 Aplica migraciones automáticamente**
4. **🌱 Inicializa datos por defecto**

## 🚀 **Cómo Funciona**

### **1. Al iniciar la aplicación (`Program.cs`):**
```csharp
// Se ejecuta automáticamente al iniciar
await PostgreSqlConfiguration.SetupDatabaseAsync(app.Services);
```

### **2. Flujo de configuración automática:**
```
Inicio de App
     ↓
¿Existe la BD?
     ↓
    NO → Conectar a 'postgres' → Crear BD
     ↓
¿Hay migraciones pendientes?
     ↓
    SÍ → Aplicar migraciones
     ↓
¿Existen datos por defecto?
     ↓
    NO → Crear roles y admin por defecto
     ↓
   ✅ Aplicación lista
```

## ⚙️ **Configuración en appsettings.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ListaDeBodas;Username=postgres;Password=pass123;Port=5432"
  }
}
```

## 🔧 **Comandos Ya NO Necesarios**

Estos comandos **ya no son necesarios** porque se ejecutan automáticamente:

```bash
# ❌ Ya no necesitas hacer esto manualmente
dotnet ef database update --project Infra --startup-project Api

# ❌ Ya no necesitas crear la base de datos manualmente
psql -U postgres -c "CREATE DATABASE ListaDeBodas;"
```

## 🎯 **Para Ejecutar la Aplicación**

### **Opción 1: Ejecutar directamente**
```bash
cd Api
dotnet run
```

### **Opción 2: Con URL específica**
```bash
cd Api
dotnet run --urls="https://localhost:7002"
```

### **Opción 3: Desde la raíz del proyecto**
```bash
dotnet run --project Api
```

## ✅ **Lo que Sucede Automáticamente**

1. **📊 Logs de inicio:**
   ```
   [INFO] Starting complete database setup...
   [INFO] Checking if database exists...
   [INFO] Creating database...
   [INFO] Database 'ListaDeBodas' created successfully.
   [INFO] Starting database migration...
   [INFO] Found 1 pending migrations: InitialCreate
   [INFO] Database migrations applied successfully.
   [INFO] Starting database initialization...
   [INFO] Database initialization completed successfully.
   [INFO] Database setup completed successfully.
   ```

2. **🗄️ Estructura creada:**
   - Tablas: `Users`, `Roles`, `UserRoles`
   - Índices y claves foráneas
   - Constraints de auditoría

3. **🌱 Datos iniciales:**
   - Roles: Admin, User, Guest
   - Usuario administrador por defecto

## 🔄 **Métodos Disponibles**

### **Configuración Completa (Recomendado):**
```csharp
await PostgreSqlConfiguration.SetupDatabaseAsync(serviceProvider);
```

### **Métodos Individuales:**
```csharp
// Solo crear BD si no existe
await PostgreSqlConfiguration.EnsureDatabaseExistsAsync(serviceProvider);

// Solo aplicar migraciones
await PostgreSqlConfiguration.ApplyMigrationsAsync(serviceProvider);

// Solo inicializar datos
await PostgreSqlConfiguration.InitializeDataAsync(serviceProvider);

// Verificar conectividad
var isConnected = await PostgreSqlConfiguration.CheckDatabaseConnectivityAsync(serviceProvider);
```

## 🛡️ **Manejo de Errores**

La aplicación maneja automáticamente:

- ✅ **Conexión fallida**: Intenta crear la BD
- ✅ **BD no existe**: La crea automáticamente
- ✅ **Migraciones pendientes**: Las aplica automáticamente
- ✅ **Datos faltantes**: Los inicializa automáticamente
- ✅ **Logs detallados**: Para debugging

## 🚦 **Estados de la Base de Datos**

| Estado | Acción Automática |
|--------|------------------|
| BD no existe | Crea la BD |
| BD existe, sin tablas | Aplica migraciones |
| BD con tablas, sin datos | Inicializa datos |
| BD completa | No hace nada |

## 🔍 **Para Debugging**

Si hay problemas, verifica:

1. **PostgreSQL está ejecutándose:**
   ```bash
   pg_ctl status
   ```

2. **Credenciales correctas en appsettings.json**

3. **Logs de la aplicación** (se muestran en consola)

## 🎉 **Resultado Final**

Con esta configuración, **simplemente ejecutas `dotnet run`** y la aplicación:

- ✅ Crea la base de datos si no existe
- ✅ Aplica todas las migraciones
- ✅ Inicializa datos por defecto
- ✅ Está lista para usar

**¡No más comandos manuales de migración!** 🚀
