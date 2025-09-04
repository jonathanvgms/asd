using Domain.Entities;

namespace Domain.Interfaces;

public interface IUserRoleRepository
{
    Task<IEnumerable<UserRole>> GetUserRolesAsync(Guid userId);
    Task<IEnumerable<UserRole>> GetRoleUsersAsync(int roleId);
    Task<UserRole> AssignRoleToUserAsync(Guid userId, int roleId, Guid? assignedBy = null);
    Task<bool> RemoveRoleFromUserAsync(Guid userId, int roleId);
    Task<bool> UserHasRoleAsync(Guid userId, int roleId);
    Task<IEnumerable<Role>> GetUserRolesOnlyAsync(Guid userId);
}
