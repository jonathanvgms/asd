using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Data.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> entity)
    {
        // Composite primary key
        entity.HasKey(e => new { e.UserId, e.RoleId });

        entity.Property(e => e.AssignedAt)
            .IsRequired();

        // Foreign key relationships
        entity.HasOne(e => e.User)
              .WithMany(u => u.UserRoles)
              .HasForeignKey(e => e.UserId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Role)
              .WithMany(r => r.UserRoles)
              .HasForeignKey(e => e.RoleId)
              .OnDelete(DeleteBehavior.Cascade);

        // Table name
        entity.ToTable("UserRoles");
    }
}
