using FluentValidation;
using TaskFlow.Api.Contracts.Tasks;

namespace TaskFlow.Api.Validators;

public class CreateTaskRequestValidator: AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required").MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");
    }
}