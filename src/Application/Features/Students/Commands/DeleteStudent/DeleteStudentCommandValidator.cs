using FluentValidation;

namespace WebApplication1.Application.Features.Students.Commands
{
 public class DeleteStudentCommandValidator : AbstractValidator<DeleteStudentCommand>
 {
 public DeleteStudentCommandValidator()
 {
 RuleFor(x => x.Id).GreaterThan(0).WithMessage("{PropertyName} is required.");
 }
 }
}
