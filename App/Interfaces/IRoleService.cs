using Shared.DTOs;

namespace App.Interfaces;

public interface IRoleService
{
    Task<RoleDto?> GetByIdAsync(int id);
    Task<RoleDto?> GetByNameAsync(string name);
    Task<IEnumerable<RoleDto>> GetAllAsync();
    Task<IEnumerable<RoleDto>> GetActiveRolesAsync();
    Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto);
    Task<RoleDto> UpdateAsync(int id, UpdateRoleDto updateRoleDto);
    Task<bool> DeleteAsync(int id);
}
