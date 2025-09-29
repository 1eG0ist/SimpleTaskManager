using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Tasks;
using TaskManager.Application.Tasks.Dto;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponseDto>), 200)]
    public async Task<ActionResult<IReadOnlyList<TaskResponseDto>>> GetTasks([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var tasks = await _service.GetTasksAsync(status, cancellationToken);
        return Ok(tasks);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), 201)]
    public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] CreateTaskRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateTaskAsync(requestDto, cancellationToken);
        return Created($"/api/tasks/{created.Id}", created);
    }
}
