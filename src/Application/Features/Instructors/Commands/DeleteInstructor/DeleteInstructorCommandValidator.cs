using FluentValidation;

namespace WebApplication1.Application.Features.Instructors.Commands
{
 public class DeleteInstructorCommandValidator : AbstractValidator<DeleteInstructorCommand>
 {
 public DeleteInstructorCommandValidator()
 {
 RuleFor(x => x.Id).GreaterThan(0).WithMessage("{PropertyName} is required.");
 }
 }
}
