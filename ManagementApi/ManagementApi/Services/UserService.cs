using ManagementApi.DTOs;
using ManagementApi.Entities;
using ManagementApi.Interfaces;

namespace ManagementApi.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(u => new UserResponseDto
        {
            UsuarioId = u.UsuarioId,
            Email = u.Email,
            Activo = u.Activo,
            NombreRol = u.Rol?.NombreRol,
            NombrePropietario = u.Propietario?.Nombre
        });
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(Guid id)
    {
        var u = await _userRepository.GetByIdAsync(id);
        if (u == null) return null;
        return new UserResponseDto
        {
            UsuarioId = u.UsuarioId,
            Email = u.Email,
            Activo = u.Activo,
            NombreRol = u.Rol?.NombreRol,
            NombrePropietario = u.Propietario?.Nombre
        };
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
    {
        // NOTA: En un proyecto real, usar una librería como BCrypt.Net para hashear la contraseña.
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            UsuarioId = Guid.NewGuid(),
            Email = dto.Email,
            PasswordHash = passwordHash, // Guardar el hash, no la contraseña en texto plano.
            RolId = dto.RolId,
            PropietarioId = dto.PropietarioId,
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };

        var newUser = await _userRepository.AddAsync(user);
        // No se puede obtener el rol/propietario aquí sin otra llamada a la DB,
        // se devuelve un DTO parcial o se hace otra consulta.
        return await GetUserByIdAsync(newUser.UsuarioId);
    }

    public async Task<bool> UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.Email = dto.Email;
        user.RolId = dto.RolId;
        user.PropietarioId = dto.PropietarioId;
        user.Activo = dto.Activo ?? user.Activo;

        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        await _userRepository.DeleteAsync(id);
        return true;
    }
}