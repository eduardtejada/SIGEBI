using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Catalog;

public enum BookStatus { Available, Loaned, Reserved, OutOfService }

public class Book : AuditEntity
{
    public Guid Id { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public BookStatus Status { get; set; }

    /// <summary>
    /// RN-INV: solo se puede prestar un recurso en estado Disponible.
    /// </summary>
    public bool IsAvailable() => Status == BookStatus.Available;
}
