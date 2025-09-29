using System;

namespace TaskManager.Application.Tasks.Dto;

public sealed record CreateTaskRequestDto(
    string Title,
    string? Description,
    string? Status,
    DateTimeOffset? DueDate,
    Guid? AssignedUserId
);
