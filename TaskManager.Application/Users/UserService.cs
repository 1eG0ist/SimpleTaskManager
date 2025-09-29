using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.Common.Mapping;
using TaskManager.Application.Users.Dto;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Users;

public class UserService : IUserService
{
    private readonly IAppDbContext _db;

    public UserService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _db.Users
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

        return users.Select(u => u.ToResponse()).ToList();
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto requestDto, CancellationToken cancellationToken)
    {
        var exists = await _db.Users.AnyAsync(u => u.Email == requestDto.Email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("User with this email already exists.");
        }

        var entity = new User
        {
            Id = Guid.NewGuid(),
            Email = requestDto.Email,
            Name = requestDto.Name,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Users.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return entity.ToResponse();
    }
}
