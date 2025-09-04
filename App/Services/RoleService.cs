using App.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Shared.DTOs;

namespace App.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        var role = await _roleRepository.GetByIdAsync(id);
        return role != null ? MapToRoleDto(role) : null;
    }

    public async Task<RoleDto?> GetByNameAsync(string name)
    {
        var role = await _roleRepository.GetByNameAsync(name);
        return role != null ? MapToRoleDto(role) : null;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        var roles = await _roleRepository.GetAllAsync();
        return roles.Select(MapToRoleDto);
    }

    public async Task<IEnumerable<RoleDto>> GetActiveRolesAsync()
    {
        var roles = await _roleRepository.GetActiveRolesAsync();
        return roles.Select(MapToRoleDto);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto)
    {
        if (await _roleRepository.NameExistsAsync(createRoleDto.Name))
            throw new InvalidOperationException("Role name already exists");

        var role = new Role
        {
            Name = createRoleDto.Name,
            Description = createRoleDto.Description,
            RoleType = createRoleDto.RoleType,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system" // TODO: Obtener usuario actual del contexto
        };

        var createdRole = await _roleRepository.CreateAsync(role);
        return MapToRoleDto(createdRole);
    }

    public async Task<RoleDto> UpdateAsync(int id, UpdateRoleDto updateRoleDto)
    {
        var role = await _roleRepository.GetByIdAsync(id);
        if (role == null)
            throw new InvalidOperationException("Role not found");

        // Check unique constraint only if name changed
        if (role.Name != updateRoleDto.Name && await _roleRepository.NameExistsAsync(updateRoleDto.Name))
            throw new InvalidOperationException("Role name already exists");

        role.Name = updateRoleDto.Name;
        role.Description = updateRoleDto.Description;
        role.RoleType = updateRoleDto.RoleType;
        role.IsActive = updateRoleDto.IsActive;
        role.MarkAsUpdated("system"); // TODO: Obtener usuario actual del contexto

        var updatedRole = await _roleRepository.UpdateAsync(role);
        return MapToRoleDto(updatedRole);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _roleRepository.DeleteAsync(id);
    }

    private static RoleDto MapToRoleDto(Role role)
    {
        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            RoleType = role.RoleType,
            IsActive = role.IsActive,
            CreatedAt = role.CreatedAt,
            UpdatedAt = role.UpdatedAt,
            CreatedBy = role.CreatedBy,
            UpdatedBy = role.UpdatedBy
        };
    }
}
