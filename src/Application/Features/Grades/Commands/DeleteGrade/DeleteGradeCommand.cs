using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Grades.Commands
{
 public class DeleteGradeCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteGradeCommandHandler : IRequestHandler<DeleteGradeCommand>
 {
 private readonly IRepository<Grade> _repository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteGradeCommandHandler(IRepository<Grade> repository, IUnitOfWork unitOfWork)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Grade {request.Id} not found.");
 await _repository.DeleteAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
