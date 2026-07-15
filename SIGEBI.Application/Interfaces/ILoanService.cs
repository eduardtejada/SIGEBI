using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Loans;

namespace SIGEBI.Application.Interfaces;

public interface ILoanService : IBaseService<LoanDto, SaveLoanDto, UpdateLoanDto>
{
    Task<OperationResult<IEnumerable<LoanDto>>> GetByUserIdAsync(Guid userId);

    Task<OperationResult<IEnumerable<LoanDto>>> GetOverdueAsync();
}
