using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Constants;

namespace Infra.Data.Seed;

public static class DatabaseSeeder
{
    public static void SeedData(ModelBuilder modelBuilder)
    {
        SeedRoles(modelBuilder);
        // Aquí se pueden agregar más métodos de seed para otras entidades
    }

    private static void SeedRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Name = "Administrator",
                Description = "System administrator with full access",
                RoleType = RoleTypes.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = 2,
                Name = "User",
                Description = "Regular user with limited access",
                RoleType = RoleTypes.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = 3,
                Name = "Moderator",
                Description = "Content moderator",
                RoleType = RoleTypes.Moderator,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
    }
}
