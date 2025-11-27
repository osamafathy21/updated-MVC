using MediatR;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class DeleteDepartmentCommand : IRequest
 {
 public int Id { get; set; }
 }

 public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand>
 {
 private readonly IRepository<Department> _repository;
 private readonly IUnitOfWork _unitOfWork;

 public DeleteDepartmentCommandHandler(IRepository<Department> repository, IUnitOfWork unitOfWork)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 }

 public async Task Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Department {request.Id} not found.");
 await _repository.DeleteAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
