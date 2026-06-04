namespace Showroom.DTOs;

public sealed record SystemHealthResponseDto(
    string Status,
    string Environment,
    string Application,
    DateTimeOffset TimestampUtc);
