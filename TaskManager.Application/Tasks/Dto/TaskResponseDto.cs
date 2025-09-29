using TaskManager.Application.Users.Dto;

namespace TaskManager.Application.Tasks.Dto;

public sealed record TaskResponseDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateTimeOffset? DueDate,
    ShortUserDto? AssignedUser,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt
);
