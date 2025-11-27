using FluentValidation;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
 {
 public UpdateDepartmentCommandValidator()
 {
 RuleFor(x => x.Id).GreaterThan(0).WithMessage("{PropertyName} is required.");

 RuleFor(x => x.Name)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .MaximumLength(100).WithMessage("{PropertyName} must not exceed100 characters.");

 RuleFor(x => x.Manager)
 .MaximumLength(100).WithMessage("{PropertyName} must not exceed100 characters.");
 }
 }
}
