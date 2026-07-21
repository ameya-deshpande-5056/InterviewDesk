using InterviewDesk.Application.Abstractions;

namespace InterviewDesk.Application.Authentication;

public sealed class AuthService : IAuthService
{
    private readonly IAccessTokenGenerator _accessTokenGenerator;
    private readonly IPasswordVerifier _passwordVerifier;
    private readonly IUserRepository _userRepository;

    public AuthService(
        IUserRepository userRepository,
        IPasswordVerifier passwordVerifier,
        IAccessTokenGenerator accessTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordVerifier = passwordVerifier;
        _accessTokenGenerator = accessTokenGenerator;
    }

    public async Task<AuthenticationResult?> LoginAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var user = await _userRepository.GetByEmailAsync(email.Trim().ToLowerInvariant(), cancellationToken);

        if (user is null || !_passwordVerifier.Verify(user, password))
        {
            return null;
        }

        var token = _accessTokenGenerator.Generate(user);
        return new AuthenticationResult(
            token.Value,
            token.ExpiresAtUtc,
            user.Id,
            user.FullName,
            user.Role);
    }
}
