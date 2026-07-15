namespace SIGEBI.Application.Dtos.Users;

public class UserDto : DtoBase
{
    public string FullName { get; set; } = string.Empty;
    public string InstitutionalId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool HasActivePenalty { get; set; }
}
