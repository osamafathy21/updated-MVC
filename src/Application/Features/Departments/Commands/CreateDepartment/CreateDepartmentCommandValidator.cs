using FluentValidation;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
 {
 public CreateDepartmentCommandValidator()
 {
 RuleFor(x => x.Name)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .MaximumLength(100).WithMessage("{PropertyName} must not exceed100 characters.");

 RuleFor(x => x.Manager)
 .MaximumLength(100).WithMessage("{PropertyName} must not exceed100 characters.");
 }
 }
}
