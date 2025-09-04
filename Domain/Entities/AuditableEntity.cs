namespace Domain.Entities;

/// <summary>
/// Entidad base abstracta que proporciona campos de auditoría
/// para el seguimiento de creación y modificación de registros
/// </summary>
public abstract class AuditableEntity
{
    /// <summary>
    /// Fecha y hora de creación del registro
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Usuario que creó el registro
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora de la última modificación del registro
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Usuario que realizó la última modificación del registro
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Indica si el registro está activo o ha sido eliminado lógicamente
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha y hora de eliminación lógica (si aplica)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Usuario que realizó la eliminación lógica (si aplica)
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// Marca el registro como eliminado lógicamente
    /// </summary>
    /// <param name="deletedBy">Usuario que realiza la eliminación</param>
    public virtual void MarkAsDeleted(string deletedBy)
    {
        IsActive = false;
        DeletedAt = DateTime.UtcNow;
        DeletedBy = deletedBy;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = deletedBy;
    }

    /// <summary>
    /// Restaura un registro eliminado lógicamente
    /// </summary>
    /// <param name="restoredBy">Usuario que restaura el registro</param>
    public virtual void Restore(string restoredBy)
    {
        IsActive = true;
        DeletedAt = null;
        DeletedBy = null;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = restoredBy;
    }

    /// <summary>
    /// Actualiza los campos de auditoría para modificación
    /// </summary>
    /// <param name="updatedBy">Usuario que realiza la modificación</param>
    public virtual void MarkAsUpdated(string updatedBy)
    {
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
