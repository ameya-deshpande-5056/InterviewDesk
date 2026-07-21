namespace InterviewDesk.Application.Authentication;

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAtUtc);
