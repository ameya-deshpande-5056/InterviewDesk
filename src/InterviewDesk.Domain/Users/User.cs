using InterviewDesk.Domain.Common;

namespace InterviewDesk.Domain.Users;

public sealed class User : Entity
{
    public const int EmailMaxLength = 256;
    public const int FullNameMaxLength = 100;

    private User()
    {
    }

    private User(string? fullName, string? email, string? passwordHash, UserRole role)
    {
        FullName = Guard.Required(fullName, nameof(fullName), FullNameMaxLength);
        Email = Guard.Required(email, nameof(email), EmailMaxLength).ToLowerInvariant();
        PasswordHash = Guard.Required(passwordHash, nameof(passwordHash));
        Role = Guard.Defined(role, nameof(role));
    }

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public static User Create(string? fullName, string? email, string? passwordHash, UserRole role)
    {
        return new User(fullName, email, passwordHash, role);
    }
}
