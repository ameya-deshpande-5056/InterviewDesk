using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.Tickets;
using InterviewDesk.Application.ReferenceData;
using InterviewDesk.Infrastructure.Persistence;
using InterviewDesk.Infrastructure.Tickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InterviewDesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

        services.AddDbContext<InterviewDeskDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServer =>
                sqlServer.EnableRetryOnFailure()));

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReferenceDataRepository, ReferenceDataRepository>();
        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<InterviewDeskDbContext>());
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IReferenceDataService, ReferenceDataService>();
        services.AddSingleton<ITicketNumberGenerator, TicketNumberGenerator>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
