using SIGEBI.Application.Dtos.Users;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Users;
using SIGEBI.Persistence.Interfaces.Users;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Users.
/// Encapsula las reglas de negocio relacionadas con el acceso de usuarios (RN-ACC).
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<OperationResult<IEnumerable<UserDto>>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return OperationResult<IEnumerable<UserDto>>.Success(users.Select(ToDto));
    }

    public async Task<OperationResult<UserDto>> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            return OperationResult<UserDto>.Failure("El usuario solicitado no existe.");
        }

        return OperationResult<UserDto>.Success(ToDto(user));
    }

    public async Task<OperationResult<UserDto>> GetByInstitutionalIdAsync(string institutionalId)
    {
        var user = await _userRepository.GetByInstitutionalIdAsync(institutionalId);
        if (user is null)
        {
            return OperationResult<UserDto>.Failure("No existe un usuario con ese identificador institucional.");
        }

        return OperationResult<UserDto>.Success(ToDto(user));
    }

    public async Task<OperationResult<bool>> IsEligibleForLoanAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return OperationResult<bool>.Failure("El usuario solicitado no existe.");
        }

        return OperationResult<bool>.Success(user.IsEligibleForLoan());
    }

    public async Task<OperationResult> SaveAsync(SaveUserDto dto)
    {
        var existingByEmail = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingByEmail is not null)
        {
            return OperationResult.Failure("Ya existe un usuario registrado con ese correo.");
        }

        var existingById = await _userRepository.GetByInstitutionalIdAsync(dto.InstitutionalId);
        if (existingById is not null)
        {
            return OperationResult.Failure("Ya existe un usuario registrado con ese identificador institucional.");
        }

        if (!Enum.TryParse<UserType>(dto.Type, true, out var type))
        {
            return OperationResult.Failure("El tipo de usuario indicado no es válido.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            InstitutionalId = dto.InstitutionalId,
            Email = dto.Email,
            Type = type,
            Status = UserStatus.Active,
            HasActivePenalty = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _userRepository.AddAsync(user);
        return OperationResult.Success("Usuario registrado exitosamente.");
    }

    public async Task<OperationResult> UpdateAsync(UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(dto.Id);
        if (user is null)
        {
            return OperationResult.Failure("El usuario solicitado no existe.");
        }

        if (!Enum.TryParse<UserType>(dto.Type, true, out var type) ||
            !Enum.TryParse<UserStatus>(dto.Status, true, out var status))
        {
            return OperationResult.Failure("El tipo o estado de usuario indicado no es válido.");
        }

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        user.Type = type;
        user.Status = status;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = dto.UpdatedBy;

        await _userRepository.UpdateAsync(user);
        return OperationResult.Success("Usuario actualizado exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            return OperationResult.Failure("El usuario solicitado no existe.");
        }

        await _userRepository.DeleteAsync(id);
        return OperationResult.Success("Usuario eliminado exitosamente.");
    }

    private static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        InstitutionalId = user.InstitutionalId,
        Email = user.Email,
        Type = user.Type.ToString(),
        Status = user.Status.ToString(),
        HasActivePenalty = user.HasActivePenalty,
        CreatedAt = user.CreatedAt,
        CreatedBy = user.CreatedBy,
        UpdatedAt = user.UpdatedAt,
        UpdatedBy = user.UpdatedBy
    };
}
