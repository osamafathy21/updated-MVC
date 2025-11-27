using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Students.Commands
{
 public class DeleteStudentCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand>
 {
 private readonly IRepository<Student> _repository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteStudentCommandHandler(IRepository<Student> repository, IUnitOfWork unitOfWork)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Student {request.Id} not found.");
 await _repository.DeleteAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
