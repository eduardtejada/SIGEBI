using SIGEBI.Domain.Base;

namespace SIGEBI.Domain.Entities.Users;

public enum UserType { Student, Teacher, LibraryStaff, Administrator, Auditor }
public enum UserStatus { Active, Inactive }

public class User : AuditEntity
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string InstitutionalId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserType Type { get; set; }
    public UserStatus Status { get; set; }
    public bool HasActivePenalty { get; set; }

    /// <summary>
    /// RN-ACC: usuario debe estar activo y sin penalización activa para solicitar préstamos.
    /// </summary>
    public bool IsEligibleForLoan() =>
        Status == UserStatus.Active && !HasActivePenalty;
}
