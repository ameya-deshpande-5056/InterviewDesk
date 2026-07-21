using InterviewDesk.Domain.Users;

namespace InterviewDesk.Application.Abstractions;

public interface IPasswordVerifier
{
    bool Verify(User user, string password);
}
