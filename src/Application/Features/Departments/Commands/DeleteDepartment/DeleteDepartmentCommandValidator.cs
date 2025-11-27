using FluentValidation;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class DeleteDepartmentCommandValidator : AbstractValidator<DeleteDepartmentCommand>
 {
 public DeleteDepartmentCommandValidator()
 {
 RuleFor(x => x.Id).GreaterThan(0).WithMessage("{PropertyName} is required.");
 }
 }
}
