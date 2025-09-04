using Shared.DTOs;

namespace App.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<UserDto?> GetByEmailAsync(string email);
    Task<UserDto?> GetByUserNameAsync(string userName);
    Task<IEnumerable<UserListDto>> GetAllAsync();
    Task<IEnumerable<UserListDto>> GetUsersByRoleAsync(int roleId);
    Task<UserDto> CreateAsync(CreateUserDto createUserDto);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateUserDto);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> AssignRoleAsync(Guid userId, int roleId);
    Task<bool> RemoveRoleAsync(Guid userId, int roleId);
    Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userId);
}
