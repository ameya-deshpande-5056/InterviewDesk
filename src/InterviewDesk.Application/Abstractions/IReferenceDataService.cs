using InterviewDesk.Application.ReferenceData;

namespace InterviewDesk.Application.Abstractions;

public interface IReferenceDataService
{
    Task<IReadOnlyList<ReferenceItem>> GetCategoriesAsync(CancellationToken cancellationToken);
}
