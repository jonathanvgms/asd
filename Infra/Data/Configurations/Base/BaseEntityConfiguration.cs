using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infra.Data.Configurations.Base;

/// <summary>
/// Base configuration class with common patterns for all entities
/// </summary>
/// <typeparam name="TEntity">The entity type to configure</typeparam>
public abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : class
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        ConfigureEntity(builder);
        ConfigureProperties(builder);
        ConfigureIndexes(builder);
        ConfigureRelationships(builder);
    }

    /// <summary>
    /// Configure the entity (table name, keys, etc.)
    /// </summary>
    protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);

    /// <summary>
    /// Configure entity properties (required, max length, etc.)
    /// </summary>
    protected virtual void ConfigureProperties(EntityTypeBuilder<TEntity> builder) { }

    /// <summary>
    /// Configure indexes and constraints
    /// </summary>
    protected virtual void ConfigureIndexes(EntityTypeBuilder<TEntity> builder) { }

    /// <summary>
    /// Configure relationships with other entities
    /// </summary>
    protected virtual void ConfigureRelationships(EntityTypeBuilder<TEntity> builder) { }
}
