using InterviewDesk.Application.Abstractions;
using InterviewDesk.Application.Common;
using InterviewDesk.Domain.Tickets;

namespace InterviewDesk.Application.Tickets;

public sealed class TicketService : ITicketService
{
    private readonly IReferenceDataRepository _referenceDataRepository;
    private readonly ITicketNumberGenerator _ticketNumberGenerator;
    private readonly ITicketRepository _ticketRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(
        ITicketRepository ticketRepository,
        IReferenceDataRepository referenceDataRepository,
        ITicketNumberGenerator ticketNumberGenerator,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _ticketRepository = ticketRepository;
        _referenceDataRepository = referenceDataRepository;
        _ticketNumberGenerator = ticketNumberGenerator;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public Task<PagedResult<TicketListItem>> GetPageAsync(
        int pageNumber,
        int pageSize,
        TicketStatus? status,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), pageNumber, "Page number must be positive.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Page size must be between 1 and 100.");
        }

        return _ticketRepository.GetPageAsync(pageNumber, pageSize, status, cancellationToken);
    }

    public Task<TicketDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _ticketRepository.GetDetailsAsync(id, cancellationToken);
    }

    public async Task<TicketDetails> CreateAsync(
        CreateTicketCommand command,
        CancellationToken cancellationToken)
    {
        await EnsureReferencesExistAsync(
            command.CategoryId,
            command.CreatedByUserId,
            cancellationToken);

        var ticket = Ticket.Create(
            _ticketNumberGenerator.Create(),
            command.Title,
            command.Description,
            command.Priority,
            command.CategoryId,
            command.CreatedByUserId,
            _timeProvider.GetUtcNow());

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _ticketRepository.GetDetailsAsync(ticket.Id, cancellationToken)
            ?? throw new InvalidOperationException("The created ticket could not be loaded.");
    }

    public async Task<TicketDetails?> UpdateAsync(
        UpdateTicketCommand command,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdForUpdateAsync(command.Id, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        if (!await _referenceDataRepository.CategoryExistsAsync(command.CategoryId, cancellationToken))
        {
            throw new ArgumentException("Category does not exist.", nameof(command.CategoryId));
        }

        _ticketRepository.SetOriginalRowVersion(ticket, ParseRowVersion(command.RowVersion));
        ticket.UpdateDetails(
            command.Title,
            command.Description,
            command.Priority,
            command.CategoryId,
            _timeProvider.GetUtcNow());

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await _ticketRepository.GetDetailsAsync(ticket.Id, cancellationToken);
    }

    public async Task<TicketDetails?> ChangeStatusAsync(
        ChangeTicketStatusCommand command,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdForUpdateAsync(command.Id, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        _ticketRepository.SetOriginalRowVersion(ticket, ParseRowVersion(command.RowVersion));
        ticket.ChangeStatus(command.Status, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _ticketRepository.GetDetailsAsync(ticket.Id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        string? rowVersion,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdForUpdateAsync(id, cancellationToken);

        if (ticket is null)
        {
            return false;
        }

        _ticketRepository.SetOriginalRowVersion(ticket, ParseRowVersion(rowVersion));
        _ticketRepository.Remove(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureReferencesExistAsync(
        Guid categoryId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (!await _referenceDataRepository.CategoryExistsAsync(categoryId, cancellationToken))
        {
            throw new ArgumentException("Category does not exist.", nameof(categoryId));
        }

        if (!await _referenceDataRepository.UserExistsAsync(userId, cancellationToken))
        {
            throw new ArgumentException("User does not exist.", nameof(userId));
        }
    }

    private static byte[] ParseRowVersion(string? rowVersion)
    {
        if (string.IsNullOrWhiteSpace(rowVersion))
        {
            throw new ArgumentException("Row version is required.", nameof(rowVersion));
        }

        try
        {
            var value = Convert.FromBase64String(rowVersion);

            return value.Length == 8
                ? value
                : throw new ArgumentException("Row version must contain eight bytes.", nameof(rowVersion));
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("Row version must be Base64.", nameof(rowVersion), exception);
        }
    }
}
