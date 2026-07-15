namespace SIGEBI.Application.Dtos.Users;

public class SaveUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string InstitutionalId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}
