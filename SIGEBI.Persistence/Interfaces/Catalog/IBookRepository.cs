using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Domain.Repository;

namespace SIGEBI.Persistence.Interfaces.Catalog;

public interface IBookRepository : IBaseRepository<Book>
{
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<IEnumerable<Book>> GetByStatusAsync(BookStatus status);
    Task<IEnumerable<Book>> GetAvailableAsync();
}
