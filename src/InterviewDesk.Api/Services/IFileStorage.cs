namespace InterviewDesk.Api.Services;

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(IFormFile file, CancellationToken cancellationToken);
}

public sealed record StoredFile(string StorageName, long Length);
