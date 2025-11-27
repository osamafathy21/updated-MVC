using MediatR;
using AutoMapper;
using WebApplication1.Domain.Entities;
using WebApplication1.Domain.Repositories;

namespace WebApplication1.Application.Features.Departments.Commands
{
 public class CreateDepartmentCommand : IRequest<int>
 {
 public string Name { get; set; } = string.Empty;
 public string Manager { get; set; } = string.Empty;
 }

 public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, int>
 {
 private readonly IRepository<Department> _repository;
 private readonly IUnitOfWork _unitOfWork;
 private readonly IMapper _mapper;

 public CreateDepartmentCommandHandler(IRepository<Department> repository, IUnitOfWork unitOfWork, IMapper mapper)
 {
 _repository = repository;
 _unitOfWork = unitOfWork;
 _mapper = mapper;
 }

 public async Task<int> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
 {
 var entity = _mapper.Map<Department>(request);
 await _repository.AddAsync(entity, cancellationToken);
 await _unitOfWork.SaveChangesAsync(cancellationToken);
 return entity.Id;
 }
 }
}
