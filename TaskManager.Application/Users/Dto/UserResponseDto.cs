using System;

namespace TaskManager.Application.Users.Dto;

public sealed record UserResponseDto(Guid Id, string Email, string Name, DateTimeOffset CreatedAt);
