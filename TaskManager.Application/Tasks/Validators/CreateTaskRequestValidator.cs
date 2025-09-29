using System;
using System.Linq;
using FluentValidation;
using TaskManager.Application.Tasks.Dto;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Tasks.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequestDto>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(4000)
            .When(x => x.Description is not null);

        RuleFor(x => x.Status)
            .Must(BeValidStatus)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage($"Status must be one of: {string.Join(", ", Enum.GetNames(typeof(TaskStatusProgress)))}");
    }

    private static bool BeValidStatus(string? status) =>
        Enum.GetNames(typeof(TaskStatusProgress)).Contains(status, StringComparer.OrdinalIgnoreCase);
}
