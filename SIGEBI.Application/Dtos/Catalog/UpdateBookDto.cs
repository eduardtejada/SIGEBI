namespace SIGEBI.Application.Dtos.Catalog;


public class UpdateBookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}
