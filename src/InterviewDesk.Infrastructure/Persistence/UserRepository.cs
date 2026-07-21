using InterviewDesk.Application.Abstractions;
using InterviewDesk.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace InterviewDesk.Infrastructure.Persistence;

internal sealed class UserRepository : IUserRepository
{
    private readonly InterviewDeskDbContext _dbContext;

    public UserRepository(InterviewDeskDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
    }
}
