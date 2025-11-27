using FluentValidation;

namespace WebApplication1.Application.Features.Instructors.Commands
{
 public class CreateInstructorCommandValidator : AbstractValidator<CreateInstructorCommand>
 {
 public CreateInstructorCommandValidator()
 {
 RuleFor(x => x.FirstName)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .NotNull()
 .MaximumLength(50).WithMessage("{PropertyName} must not exceed50 characters.");

 RuleFor(x => x.LastName)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .NotNull()
 .MaximumLength(50).WithMessage("{PropertyName} must not exceed50 characters.");

 RuleFor(x => x.HireDate)
 .Must(d => d <= DateTime.UtcNow)
 .WithMessage("{PropertyName} cannot be in the future.");

 RuleFor(x => x.DepartmentId)
 .GreaterThan(0).WithMessage("{PropertyName} is required.");
 }
 }
}
