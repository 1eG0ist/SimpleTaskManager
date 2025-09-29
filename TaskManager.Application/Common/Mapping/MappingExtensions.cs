using TaskManager.Application.Tasks.Dto;
using TaskManager.Application.Users.Dto;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Common.Mapping;

public static class MappingExtensions
{
    public static UserResponseDto ToResponse(this User user) =>
        new(user.Id, user.Email, user.Name, user.CreatedAt);

    public static TaskResponseDto ToResponse(this TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.DueDate,
            task.AssignedUser is null ? null : new ShortUserDto(task.AssignedUser.Id, task.AssignedUser.Name),
            task.CreatedAt,
            task.UpdatedAt
        );
}
