using System.ComponentModel.DataAnnotations;
using InterviewDesk.Domain.Users;

namespace InterviewDesk.Api.Contracts.Authentication;

public sealed record LoginRequest(
    [property: Required, EmailAddress, StringLength(User.EmailMaxLength)] string? Email,
    [property: Required, StringLength(128, MinimumLength = 8)] string? Password);
