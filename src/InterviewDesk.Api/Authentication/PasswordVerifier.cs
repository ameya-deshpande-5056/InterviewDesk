using InterviewDesk.Application.Abstractions;
using InterviewDesk.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace InterviewDesk.Api.Authentication;

internal sealed class PasswordVerifier : IPasswordVerifier
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public bool Verify(User user, string password)
    {
        return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
            is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
