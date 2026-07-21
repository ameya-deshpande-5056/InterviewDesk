using InterviewDesk.Domain.Users;

namespace InterviewDesk.Application.Authentication;

public sealed record AuthenticationResult(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    Guid UserId,
    string FullName,
    UserRole Role);
