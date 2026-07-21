using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.ReferenceData;
using Microsoft.EntityFrameworkCore;

namespace InterviewDesk.Infrastructure.Persistence;

internal sealed class ReferenceDataRepository : IReferenceDataRepository
{
    private readonly InterviewDeskDbContext _dbContext;

    public ReferenceDataRepository(InterviewDeskDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> CategoryExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.TicketCategories
            .AsNoTracking()
            .AnyAsync(category => category.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<ReferenceItem>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.TicketCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new ReferenceItem(category.Id, category.Name))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> UserExistsAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Id == id, cancellationToken);
    }
}
