using SIGEBI.Application.Dtos.Returns;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Domain.Entities.Loans;
using SIGEBI.Domain.Entities.Penalties;
using SIGEBI.Domain.Entities.Returns;
using SIGEBI.Persistence.Interfaces.Catalog;
using SIGEBI.Persistence.Interfaces.Loans;
using SIGEBI.Persistence.Interfaces.Penalties;
using SIGEBI.Persistence.Interfaces.Returns;
using SIGEBI.Persistence.Interfaces.Users;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Returns.
/// Coordina Loans, Catalog y Penalties: al procesar una devolución libera el recurso
/// y, si la devolución es tardía, genera automáticamente una penalización (RN-PEN).
/// </summary>
public class ReturnService : IReturnService
{
    private readonly IReturnRepository _returnRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IUserRepository _userRepository;

    public ReturnService(
        IReturnRepository returnRepository,
        ILoanRepository loanRepository,
        IBookRepository bookRepository,
        IPenaltyRepository penaltyRepository,
        IUserRepository userRepository)
    {
        _returnRepository = returnRepository;
        _loanRepository = loanRepository;
        _bookRepository = bookRepository;
        _penaltyRepository = penaltyRepository;
        _userRepository = userRepository;
    }

    public async Task<OperationResult<IEnumerable<ReturnDto>>> GetAllAsync()
    {
        var returns = await _returnRepository.GetAllAsync();
        return OperationResult<IEnumerable<ReturnDto>>.Success(returns.Select(ToDto));
    }

    public async Task<OperationResult<ReturnDto>> GetByIdAsync(Guid id)
    {
        var entity = await _returnRepository.GetByIdAsync(id);
        if (entity is null)
        {
            return OperationResult<ReturnDto>.Failure("La devolución solicitada no existe.");
        }

        return OperationResult<ReturnDto>.Success(ToDto(entity));
    }

    public async Task<OperationResult<IEnumerable<ReturnDto>>> GetLateReturnsAsync()
    {
        var returns = await _returnRepository.GetLateReturnsAsync();
        return OperationResult<IEnumerable<ReturnDto>>.Success(returns.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SaveReturnDto dto)
    {
        var loan = await _loanRepository.GetByIdAsync(dto.LoanId);
        if (loan is null)
        {
            return OperationResult.Failure("El préstamo asociado no existe.");
        }

        if (loan.Status == LoanStatus.Returned)
        {
            return OperationResult.Failure("Este préstamo ya fue devuelto previamente.");
        }

        var existingReturn = await _returnRepository.GetByLoanIdAsync(dto.LoanId);
        if (existingReturn is not null)
        {
            return OperationResult.Failure("Ya existe una devolución registrada para este préstamo.");
        }

        var returnDate = DateTime.UtcNow;
        var isLate = returnDate > loan.DueDate;

        var returnEntity = new Return
        {
            Id = Guid.NewGuid(),
            LoanId = dto.LoanId,
            ProcessedByUserId = dto.ProcessedByUserId,
            ReturnDate = returnDate,
            IsLate = isLate,
            Observations = dto.Observations,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _returnRepository.AddAsync(returnEntity);

        // RN-PRE: al devolver, el préstamo cambia de estado.
        loan.Status = LoanStatus.Returned;
        loan.UpdatedAt = DateTime.UtcNow;
        loan.UpdatedBy = dto.CreatedBy;
        await _loanRepository.UpdateAsync(loan);

        // RN-INV: el recurso vuelve a estar disponible.
        var book = await _bookRepository.GetByIdAsync(loan.BookId);
        if (book is not null)
        {
            book.Status = BookStatus.Available;
            await _bookRepository.UpdateAsync(book);
        }

        // RN-PEN: una devolución tardía genera automáticamente una penalización activa.
        if (isLate)
        {
            var penalty = new Penalty
            {
                Id = Guid.NewGuid(),
                UserId = loan.UserId,
                LoanId = loan.Id,
                Reason = "Devolución tardía del recurso prestado.",
                Status = PenaltyStatus.Active,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy
            };
            await _penaltyRepository.AddAsync(penalty);

            var user = await _userRepository.GetByIdAsync(loan.UserId);
            if (user is not null)
            {
                user.HasActivePenalty = true;
                await _userRepository.UpdateAsync(user);
            }
        }

        return OperationResult.Success(isLate
            ? "Devolución registrada. Se generó una penalización por retraso."
            : "Devolución registrada exitosamente.");
    }

    public async Task<OperationResult> UpdateAsync(UpdateReturnDto dto)
    {
        var entity = await _returnRepository.GetByIdAsync(dto.Id);
        if (entity is null)
        {
            return OperationResult.Failure("La devolución solicitada no existe.");
        }

        entity.Observations = dto.Observations;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = dto.UpdatedBy;

        await _returnRepository.UpdateAsync(entity);
        return OperationResult.Success("Devolución actualizada exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var entity = await _returnRepository.GetByIdAsync(id);
        if (entity is null)
        {
            return OperationResult.Failure("La devolución solicitada no existe.");
        }

        await _returnRepository.DeleteAsync(id);
        return OperationResult.Success("Devolución eliminada exitosamente.");
    }

    private static ReturnDto ToDto(Return entity) => new()
    {
        Id = entity.Id,
        LoanId = entity.LoanId,
        ProcessedByUserId = entity.ProcessedByUserId,
        ReturnDate = entity.ReturnDate,
        IsLate = entity.IsLate,
        Observations = entity.Observations,
        CreatedAt = entity.CreatedAt,
        CreatedBy = entity.CreatedBy,
        UpdatedAt = entity.UpdatedAt,
        UpdatedBy = entity.UpdatedBy
    };
}
