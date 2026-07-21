using System.ComponentModel.DataAnnotations;

namespace InterviewDesk.Api.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required, MinLength(32)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(5, 1_440)]
    public int LifetimeMinutes { get; init; } = 60;
}
