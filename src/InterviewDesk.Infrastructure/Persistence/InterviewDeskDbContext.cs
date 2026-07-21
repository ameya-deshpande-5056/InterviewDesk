using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.Common;
using InterviewDesk.Domain.Tickets;
using InterviewDesk.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace InterviewDesk.Infrastructure.Persistence;

public sealed class InterviewDeskDbContext : DbContext, IUnitOfWork
{
    public InterviewDeskDbContext(DbContextOptions<InterviewDeskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();

    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    public DbSet<User> Users => Set<User>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException(
                "The record changed after it was loaded. Reload it and retry.",
                exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InterviewDeskDbContext).Assembly);
    }
}
