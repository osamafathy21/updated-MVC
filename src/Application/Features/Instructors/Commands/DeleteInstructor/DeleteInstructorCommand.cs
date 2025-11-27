using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Instructors.Commands
{
 public class DeleteInstructorCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteInstructorCommandHandler : IRequestHandler<DeleteInstructorCommand>
 {
 private readonly IRepository<Instructor> _repository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteInstructorCommandHandler(IRepository<Instructor> repository, IUnitOfWork unitOfWork)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteInstructorCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Instructor {request.Id} not found.");
 await _repository.DeleteAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
