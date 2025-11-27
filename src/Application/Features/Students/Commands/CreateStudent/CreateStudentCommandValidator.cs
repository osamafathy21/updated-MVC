using FluentValidation;

namespace WebApplication1.Application.Features.Students.Commands
{
 public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
 {
 public CreateStudentCommandValidator()
 {
 RuleFor(x => x.FirstName)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .MaximumLength(50).WithMessage("{PropertyName} must not exceed50 characters.");

 RuleFor(x => x.LastName)
 .NotEmpty().WithMessage("{PropertyName} is required.")
 .MaximumLength(50).WithMessage("{PropertyName} must not exceed50 characters.");

 RuleFor(x => x.EnrollmentDate)
 .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("{PropertyName} cannot be in the future.");
 }
 }
}
