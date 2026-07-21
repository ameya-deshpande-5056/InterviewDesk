using InterviewDesk.Domain.Users;

namespace InterviewDesk.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}
