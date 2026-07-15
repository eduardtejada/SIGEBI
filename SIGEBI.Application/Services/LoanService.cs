using SIGEBI.Application.Dtos.Loans;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Domain.Entities.Loans;
using SIGEBI.Persistence.Interfaces.Catalog;
using SIGEBI.Persistence.Interfaces.Loans;
using SIGEBI.Persistence.Interfaces.Users;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Loans.
/// Es el corazón del sistema: coordina Users y Catalog para aplicar las reglas
/// de negocio RN-ACC (elegibilidad del usuario) y RN-INV (disponibilidad del recurso).
/// </summary>
public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUserRepository _userRepository;

    public LoanService(
        ILoanRepository loanRepository,
        IBookRepository bookRepository,
        IUserRepository userRepository)
    {
        _loanRepository = loanRepository;
        _bookRepository = bookRepository;
        _userRepository = userRepository;
    }

    public async Task<OperationResult<IEnumerable<LoanDto>>> GetAllAsync()
    {
        var loans = await _loanRepository.GetAllAsync();
        return OperationResult<IEnumerable<LoanDto>>.Success(loans.Select(ToDto));
    }

    public async Task<OperationResult<LoanDto>> GetByIdAsync(Guid id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        if (loan is null)
        {
            return OperationResult<LoanDto>.Failure("El préstamo solicitado no existe.");
        }

        return OperationResult<LoanDto>.Success(ToDto(loan));
    }

    public async Task<OperationResult<IEnumerable<LoanDto>>> GetByUserIdAsync(Guid userId)
    {
        var loans = await _loanRepository.GetByUserIdAsync(userId);
        return OperationResult<IEnumerable<LoanDto>>.Success(loans.Select(ToDto));
    }

    public async Task<OperationResult<IEnumerable<LoanDto>>> GetOverdueAsync()
    {
        var loans = await _loanRepository.GetOverdueAsync();
        return OperationResult<IEnumerable<LoanDto>>.Success(loans.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SaveLoanDto dto)
    {
        var user = await _userRepository.GetByIdAsync(dto.UserId);
        if (user is null)
        {
            return OperationResult.Failure("El usuario solicitado no existe.");
        }

        // RN-ACC: el usuario debe estar activo y sin penalización activa.
        if (!user.IsEligibleForLoan())
        {
            return OperationResult.Failure("El usuario no es elegible para solicitar préstamos.");
        }

        var book = await _bookRepository.GetByIdAsync(dto.BookId);
        if (book is null)
        {
            return OperationResult.Failure("El recurso solicitado no existe.");
        }

        // RN-INV: solo se puede prestar un recurso en estado Disponible.
        if (!book.IsAvailable())
        {
            return OperationResult.Failure("El recurso solicitado no está disponible actualmente.");
        }

        if (dto.DueDate <= DateTime.UtcNow)
        {
            return OperationResult.Failure("La fecha límite del préstamo debe ser posterior a la fecha actual.");
        }

        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            BookId = dto.BookId,
            StartDate = DateTime.UtcNow,
            DueDate = dto.DueDate,
            Status = LoanStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _loanRepository.AddAsync(loan);

        // El recurso pasa a estado Prestado mientras dure el préstamo.
        book.Status = BookStatus.Loaned;
        await _bookRepository.UpdateAsync(book);

        return OperationResult.Success("Préstamo registrado exitosamente.");
    }

    public async Task<OperationResult> UpdateAsync(UpdateLoanDto dto)
    {
        var loan = await _loanRepository.GetByIdAsync(dto.Id);
        if (loan is null)
        {
            return OperationResult.Failure("El préstamo solicitado no existe.");
        }

        if (loan.Status is LoanStatus.Returned)
        {
            return OperationResult.Failure("No se puede modificar un préstamo que ya fue devuelto.");
        }

        loan.DueDate = dto.DueDate;
        loan.Status = loan.IsOverdue() ? LoanStatus.Overdue : loan.Status;
        loan.UpdatedAt = DateTime.UtcNow;
        loan.UpdatedBy = dto.UpdatedBy;

        await _loanRepository.UpdateAsync(loan);
        return OperationResult.Success("Préstamo actualizado exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        if (loan is null)
        {
            return OperationResult.Failure("El préstamo solicitado no existe.");
        }

        if (loan.Status is LoanStatus.Active or LoanStatus.Overdue)
        {
            return OperationResult.Failure("No se puede eliminar un préstamo que se encuentra activo.");
        }

        await _loanRepository.DeleteAsync(id);
        return OperationResult.Success("Préstamo eliminado exitosamente.");
    }

    private static LoanDto ToDto(Loan loan) => new()
    {
        Id = loan.Id,
        UserId = loan.UserId,
        BookId = loan.BookId,
        StartDate = loan.StartDate,
        DueDate = loan.DueDate,
        Status = loan.Status.ToString(),
        CreatedAt = loan.CreatedAt,
        CreatedBy = loan.CreatedBy,
        UpdatedAt = loan.UpdatedAt,
        UpdatedBy = loan.UpdatedBy
    };
}
