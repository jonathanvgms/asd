using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Constants;

namespace Infra.Data;

/// <summary>
/// Clase para inicializar datos básicos en la base de datos
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Inicializa la base de datos con datos por defecto
    /// </summary>
    /// <param name="context">Contexto de la base de datos</param>
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        try
        {
            // Verificar si ya existen datos
            if (await context.Roles.AnyAsync())
            {
                return; // La base de datos ya está inicializada
            }

            // Crear roles por defecto
            var roles = new List<Role>
            {
                new Role
                {
                    Name = "Administrador",
                    Description = "Acceso completo al sistema",
                    RoleType = RoleTypes.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Role
                {
                    Name = "Usuario",
                    Description = "Usuario estándar del sistema",
                    RoleType = RoleTypes.User,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Role
                {
                    Name = "Invitado",
                    Description = "Acceso limitado de solo lectura",
                    RoleType = RoleTypes.Guest,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();

            Console.WriteLine("Database initialized with default roles.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing database: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Crea un usuario administrador por defecto
    /// </summary>
    /// <param name="context">Contexto de la base de datos</param>
    /// <param name="email">Email del administrador</param>
    /// <param name="firstName">Nombre del administrador</param>
    /// <param name="lastName">Apellido del administrador</param>
    public static async Task CreateDefaultAdminAsync(ApplicationDbContext context,
        string email = "admin@listadebodas.com",
        string firstName = "Admin",
        string lastName = "System")
    {
        try
        {
            // Verificar si ya existe un administrador
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleType == RoleTypes.Admin);
            if (adminRole == null)
            {
                throw new InvalidOperationException("Admin role not found. Run InitializeAsync first.");
            }

            var existingAdmin = await context.UserRoles
                .Include(ur => ur.User)
                .AnyAsync(ur => ur.RoleId == adminRole.Id);

            if (existingAdmin)
            {
                return; // Ya existe un administrador
            }

            // Crear usuario administrador
            var adminUser = new User
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Status = UserStatuses.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();

            // Asignar rol de administrador
            var userRole = new UserRole
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                AssignedAt = DateTime.UtcNow
            };

            await context.UserRoles.AddAsync(userRole);
            await context.SaveChangesAsync();

            Console.WriteLine($"Default admin user created: {email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating default admin: {ex.Message}");
            throw;
        }
    }
}
