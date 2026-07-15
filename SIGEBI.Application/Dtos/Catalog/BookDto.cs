namespace SIGEBI.Application.Dtos.Catalog;

public class BookDto : DtoBase
{
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public string Status { get; set; } = string.Empty;
}
