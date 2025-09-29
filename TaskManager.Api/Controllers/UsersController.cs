using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Users;
using TaskManager.Application.Users.Dto;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponseDto>), 200)]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _service.GetUsersAsync(cancellationToken);
        return Ok(users);
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserResponseDto), 201)]
    public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await _service.CreateUserAsync(requestDto, cancellationToken);
        return Created($"/api/users/{created.Id}", created);
    }
}
