namespace SIGEBI.Application.Dtos.Returns;

public class UpdateReturnDto
{
    public Guid Id { get; set; }
    public string? Observations { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}
