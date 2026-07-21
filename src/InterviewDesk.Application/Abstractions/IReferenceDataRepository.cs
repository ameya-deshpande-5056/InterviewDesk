namespace InterviewDesk.Application.Abstractions;

public interface IReferenceDataRepository
{
    Task<bool> CategoryExistsAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> UserExistsAsync(Guid id, CancellationToken cancellationToken);
}
