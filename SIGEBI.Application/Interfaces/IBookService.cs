using SIGEBI.Domain.Base;
using SIGEBI.Application.Base;
using SIGEBI.Application.Dtos.Catalog;

namespace SIGEBI.Application.Interfaces;

public interface IBookService : IBaseService<BookDto, SaveBookDto, UpdateBookDto>
{
    Task<OperationResult<IEnumerable<BookDto>>> GetAvailableAsync();

    Task<OperationResult<BookDto>> GetByIsbnAsync(string isbn);
}
