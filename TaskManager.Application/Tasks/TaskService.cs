using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.Common.Mapping;
using TaskManager.Application.Tasks.Dto;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tasks;

public class TaskService : ITaskService
{
    private readonly IAppDbContext _db;

    public TaskService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TaskResponseDto>> GetTasksAsync(string? status, CancellationToken cancellationToken)
    {
        IQueryable<TaskItem> query = _db.Tasks
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.CreatedAt);

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<TaskStatusProgress>(status, true, out var st))
                throw new ArgumentException("Invalid task status.", nameof(status));

            query = query.Where(t => t.Status == st);
        }

        var items = await query.ToListAsync(cancellationToken);
        return items.Select(t => t.ToResponse()).ToList();
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskRequestDto requestDto, CancellationToken cancellationToken)
    {
        var status = ParseStatusOrDefault(requestDto.Status);

        if (requestDto.AssignedUserId is not null)
        {
            var exists = await _db.Users.AnyAsync(u => u.Id == requestDto.AssignedUserId, cancellationToken);
            if (!exists)
                throw new ArgumentException("Assigned user not found.", nameof(requestDto.AssignedUserId));
        }

        var entity = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = requestDto.Title,
            Description = requestDto.Description,
            Status = status,
            DueDate = requestDto.DueDate,
            AssignedUserId = requestDto.AssignedUserId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Tasks.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return entity.ToResponse();
    }

    private static TaskStatusProgress ParseStatusOrDefault(string? status) =>
        string.IsNullOrWhiteSpace(status)
            ? TaskStatusProgress.New
            : (Enum.TryParse<TaskStatusProgress>(status, true, out var s)
                ? s
                : throw new ArgumentException("Invalid task status.", nameof(status)));
}
