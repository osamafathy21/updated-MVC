using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Enrollments.Commands
{
 public class DeleteEnrollmentCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteEnrollmentCommand>
 {
 private readonly IRepository<Enrollment> _repository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteEnrollmentCommandHandler(IRepository<Enrollment> repository, IUnitOfWork unitOfWork)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteEnrollmentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Enrollment {request.Id} not found.");
 await _repository.DeleteAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
