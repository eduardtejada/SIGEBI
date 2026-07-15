namespace SIGEBI.Application.Dtos;

/// <summary>
/// Propiedades base compartidas por los DTOs de lectura de la aplicación.
/// </summary>
public abstract class DtoBase
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
