using InterviewDesk.Application.Authentication;

namespace InterviewDesk.Application.Abstractions;

public interface IAuthService
{
    Task<AuthenticationResult?> LoginAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken);
}
