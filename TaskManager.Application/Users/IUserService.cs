using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Application.Users.Dto;

namespace TaskManager.Application.Users;

public interface IUserService
{
    Task<IReadOnlyList<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken);
    Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto requestDto, CancellationToken cancellationToken);
}
