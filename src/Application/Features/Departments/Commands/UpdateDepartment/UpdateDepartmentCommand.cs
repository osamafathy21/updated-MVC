using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class UpdateDepartmentCommand : IRequest
 {
 public int Id { get; set; }
 public string Name { get; set; } = string.Empty;
 public string Manager { get; set; } = string.Empty;
 }

 public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand>
 {
 private readonly IRepository<Department> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public UpdateDepartmentCommandHandler(IRepository<Department> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
 {
 var entity = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException($"Department {request.Id} not found.");
 _mapper.Map(request, entity);
 await _repository.UpdateAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 }
 }
}
