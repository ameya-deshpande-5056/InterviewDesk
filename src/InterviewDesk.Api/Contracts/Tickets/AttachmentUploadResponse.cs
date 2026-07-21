namespace InterviewDesk.Api.Contracts.Tickets;

public sealed record AttachmentUploadResponse(
    string OriginalName,
    string StorageName,
    string ContentType,
    long Length);
