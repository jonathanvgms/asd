using App.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Shared.DTOs;
using System.Security.Cryptography;
using System.Text;

namespace App.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRoleRepository _userRoleRepository;

    public UserService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUserRoleRepository userRoleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(id);
        return MapToUserDto(user, roles);
    }

    public async Task<UserDto?> GetByEmailAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null) return null;

        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(user.Id);
        return MapToUserDto(user, roles);
    }

    public async Task<UserDto?> GetByUserNameAsync(string userName)
    {
        var user = await _userRepository.GetByUserNameAsync(userName);
        if (user == null) return null;

        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(user.Id);
        return MapToUserDto(user, roles);
    }

    public async Task<IEnumerable<UserListDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(MapToUserListDto);
    }

    public async Task<IEnumerable<UserListDto>> GetUsersByRoleAsync(int roleId)
    {
        var users = await _userRepository.GetUsersByRoleAsync(roleId);
        return users.Select(MapToUserListDto);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createUserDto)
    {
        // Validate unique constraints
        if (await _userRepository.EmailExistsAsync(createUserDto.Email))
            throw new InvalidOperationException("Email already exists");

        if (await _userRepository.UserNameExistsAsync(createUserDto.UserName))
            throw new InvalidOperationException("Username already exists");

        var user = new User
        {
            Email = createUserDto.Email,
            UserName = createUserDto.UserName,
            FirstName = createUserDto.FirstName,
            LastName = createUserDto.LastName,
            PasswordHash = HashPassword(createUserDto.Password),
            Status = createUserDto.Status,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "system" // TODO: Obtener usuario actual del contexto
        };

        var createdUser = await _userRepository.CreateAsync(user);
        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(createdUser.Id);
        return MapToUserDto(createdUser, roles);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserDto updateUserDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new InvalidOperationException("User not found");

        // Check unique constraints only if values changed
        if (user.Email != updateUserDto.Email && await _userRepository.EmailExistsAsync(updateUserDto.Email))
            throw new InvalidOperationException("Email already exists");

        if (user.UserName != updateUserDto.UserName && await _userRepository.UserNameExistsAsync(updateUserDto.UserName))
            throw new InvalidOperationException("Username already exists");

        user.Email = updateUserDto.Email;
        user.UserName = updateUserDto.UserName;
        user.FirstName = updateUserDto.FirstName;
        user.LastName = updateUserDto.LastName;
        user.Status = updateUserDto.Status;
        user.MarkAsUpdated("system"); // TODO: Obtener usuario actual del contexto

        var updatedUser = await _userRepository.UpdateAsync(user);
        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(updatedUser.Id);
        return MapToUserDto(updatedUser, roles);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _userRepository.DeleteAsync(id);
    }

    public async Task<bool> AssignRoleAsync(Guid userId, int roleId)
    {
        if (!await _userRepository.ExistsAsync(userId))
            throw new InvalidOperationException("User not found");

        if (!await _roleRepository.ExistsAsync(roleId))
            throw new InvalidOperationException("Role not found");

        if (await _userRoleRepository.UserHasRoleAsync(userId, roleId))
            throw new InvalidOperationException("User already has this role");

        await _userRoleRepository.AssignRoleToUserAsync(userId, roleId);
        return true;
    }

    public async Task<bool> RemoveRoleAsync(Guid userId, int roleId)
    {
        return await _userRoleRepository.RemoveRoleFromUserAsync(userId, roleId);
    }

    public async Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userId)
    {
        var roles = await _userRoleRepository.GetUserRolesOnlyAsync(userId);
        return roles.Select(MapToRoleDto);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private static UserDto MapToUserDto(User user, IEnumerable<Role> roles)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            LastLoginAt = user.LastLoginAt,
            EmailVerified = user.EmailVerified,
            CreatedBy = user.CreatedBy,
            UpdatedBy = user.UpdatedBy,
            Roles = roles.Select(MapToRoleDto)
        };
    }

    private static UserListDto MapToUserListDto(User user)
    {
        return new UserListDto
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            FullName = user.FullName,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            EmailVerified = user.EmailVerified
        };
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
