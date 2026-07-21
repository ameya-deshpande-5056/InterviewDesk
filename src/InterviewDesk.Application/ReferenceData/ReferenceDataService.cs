using InterviewDesk.Application.Abstractions;

namespace InterviewDesk.Application.ReferenceData;

public sealed class ReferenceDataService : IReferenceDataService
{
    private readonly IReferenceDataRepository _repository;

    public ReferenceDataService(IReferenceDataRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ReferenceItem>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return _repository.GetCategoriesAsync(cancellationToken);
    }
}
