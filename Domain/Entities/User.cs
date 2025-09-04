namespace Domain.Entities;

public class User : AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int Status { get; set; } = 1; // 1 = Active, 0 = Inactive
    public DateTime? LastLoginAt { get; set; }
    public bool EmailVerified { get; set; } = false;

    // Navigation properties
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    // Computed properties
    public string FullName => $"{FirstName} {LastName}".Trim();
}
