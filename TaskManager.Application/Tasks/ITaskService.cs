using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Application.Tasks.Dto;

namespace TaskManager.Application.Tasks;

public interface ITaskService
{
    Task<IReadOnlyList<TaskResponseDto>> GetTasksAsync(string? status, CancellationToken cancellationToken);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskRequestDto requestDto, CancellationToken cancellationToken);
}
