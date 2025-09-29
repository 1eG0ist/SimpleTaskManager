using System;
using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    
    [Required, MaxLength(200)]
    public string Title { get; set; } = default!;
    
    [MaxLength(5000)]
    public string? Description { get; set; }
    public TaskStatusProgress Status { get; set; } = TaskStatusProgress.New;
    public DateTimeOffset? DueDate { get; set; }

    public Guid? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
