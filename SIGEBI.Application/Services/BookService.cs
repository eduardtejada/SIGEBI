using SIGEBI.Application.Dtos.Catalog;
using SIGEBI.Application.Interfaces;
using SIGEBI.Domain.Base;
using SIGEBI.Domain.Entities.Catalog;
using SIGEBI.Persistence.Interfaces.Catalog;

namespace SIGEBI.Application.Services;

/// <summary>
/// Implementa la lógica de negocio del módulo Catalog.
/// Encapsula las reglas de negocio relacionadas con el inventario bibliográfico (RN-INV).
/// </summary>
public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<OperationResult<IEnumerable<BookDto>>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        return OperationResult<IEnumerable<BookDto>>.Success(books.Select(ToDto));
    }

    public async Task<OperationResult<BookDto>> GetByIdAsync(Guid id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
        {
            return OperationResult<BookDto>.Failure("El recurso solicitado no existe.");
        }

        return OperationResult<BookDto>.Success(ToDto(book));
    }

    public async Task<OperationResult<BookDto>> GetByIsbnAsync(string isbn)
    {
        var book = await _bookRepository.GetByIsbnAsync(isbn);
        if (book is null)
        {
            return OperationResult<BookDto>.Failure("No existe un recurso con ese ISBN.");
        }

        return OperationResult<BookDto>.Success(ToDto(book));
    }

    public async Task<OperationResult<IEnumerable<BookDto>>> GetAvailableAsync()
    {
        var books = await _bookRepository.GetAvailableAsync();
        return OperationResult<IEnumerable<BookDto>>.Success(books.Select(ToDto));
    }

    public async Task<OperationResult> SaveAsync(SaveBookDto dto)
    {
        // RN-INV: no se permiten ISBN duplicados en el catálogo.
        var existing = await _bookRepository.GetByIsbnAsync(dto.ISBN);
        if (existing is not null)
        {
            return OperationResult.Failure("Ya existe un recurso registrado con ese ISBN.");
        }

        if (dto.TotalCopies <= 0)
        {
            return OperationResult.Failure("La cantidad de copias debe ser mayor a cero.");
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            ISBN = dto.ISBN,
            Title = dto.Title,
            Author = dto.Author,
            Category = dto.Category,
            TotalCopies = dto.TotalCopies,
            Status = BookStatus.Available,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        await _bookRepository.AddAsync(book);
        return OperationResult.Success("Recurso registrado exitosamente.");
    }

    public async Task<OperationResult> UpdateAsync(UpdateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(dto.Id);
        if (book is null)
        {
            return OperationResult.Failure("El recurso solicitado no existe.");
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Category = dto.Category;
        book.TotalCopies = dto.TotalCopies;
        book.UpdatedAt = DateTime.UtcNow;
        book.UpdatedBy = dto.UpdatedBy;

        await _bookRepository.UpdateAsync(book);
        return OperationResult.Success("Recurso actualizado exitosamente.");
    }

    public async Task<OperationResult> RemoveAsync(Guid id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null)
        {
            return OperationResult.Failure("El recurso solicitado no existe.");
        }

        // RN-INV: no se puede eliminar un recurso que está actualmente prestado.
        if (book.Status == BookStatus.Loaned)
        {
            return OperationResult.Failure("No se puede eliminar un recurso que se encuentra prestado.");
        }

        await _bookRepository.DeleteAsync(id);
        return OperationResult.Success("Recurso eliminado exitosamente.");
    }

    private static BookDto ToDto(Book book) => new()
    {
        Id = book.Id,
        ISBN = book.ISBN,
        Title = book.Title,
        Author = book.Author,
        Category = book.Category,
        TotalCopies = book.TotalCopies,
        Status = book.Status.ToString(),
        CreatedAt = book.CreatedAt,
        CreatedBy = book.CreatedBy,
        UpdatedAt = book.UpdatedAt,
        UpdatedBy = book.UpdatedBy
    };
}
